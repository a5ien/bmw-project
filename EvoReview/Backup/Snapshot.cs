using System;
using System.IO;
using System.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace EvoBackup
{
    // No E-Sys or network dependency. All input belongs to a single read.
    internal sealed class Snapshot
    {
        internal readonly List<string> Lines = new List<string>();
        internal bool Matched;
        private string vinSuffix;
        private readonly Dictionary<string,List<string>> expected = new Dictionary<string,List<string>>();
        private static readonly Regex Ncd = new Regex(
            @"^(?:cafd_)?([0-9a-f]{8})\.caf\.(\d{3})[_. ](\d{3})[_. ](\d{3})\.ncd$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static XmlElement Load(string path)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null, MaxCharactersInDocument = 16777216 };
            var doc = new XmlDocument { XmlResolver = null };
            using (var reader = XmlReader.Create(path, settings)) doc.Load(reader);
            return doc.DocumentElement;
        }

        private void CheckIdentity(string value)
        {
            value = value.Trim().ToUpperInvariant();
            if (!Regex.IsMatch(value, @"^(?:[A-Z0-9]{17}|[A-Z0-9]{7})$")) return;
            string suffix = value.Substring(value.Length-7);
            if (vinSuffix != null && vinSuffix != suffix)
                throw new InvalidDataException("Vehicle identifiers disagree. Keep this run separate.");
            vinSuffix = suffix;
        }

        private void CheckHeaders(XmlElement root)
        {
            foreach (XmlNode attribute in root.SelectNodes(".//*[local-name()='header']/@*"))
                if (Regex.IsMatch(attribute.LocalName, "^(vin|vinLong|vinShort)$",RegexOptions.IgnoreCase))
                    CheckIdentity(attribute.Value);
        }

        internal void VehicleOrder(string path)
        {
            XmlElement root = Load(path);
            if ((root.LocalName != "faList" && root.LocalName != "fa") ||
                root.SelectNodes("descendant-or-self::*[local-name()='fa']").Count != 1 ||
                root.SelectNodes(".//*[local-name()='standardFA' and @typeKey!='' and @timeCriteria!='']").Count != 1)
                throw new InvalidDataException("Expected a single vehicle order with type key and build date.");
            CheckHeaders(root);
            Lines.Add("Vehicle order     FA.xml contains one standard FA");
        }

        private static string Field(XmlNode node, string field, string pattern)
        {
            var list = node.SelectNodes("./*[local-name()='" + field + "']");
            string value = list.Count == 1 ? list[0].InnerText.Trim().ToUpperInvariant() : "";
            if (!Regex.IsMatch(value, pattern)) throw new InvalidDataException("Unexpected SVT field " + field);
            return value;
        }

        private static string Version(XmlNode part, string name)
        {
            return Field(part,name,"^[0-9]{1,3}$").PadLeft(3,'0');
        }

        internal void Modules(string path)
        {
            XmlElement root = Load(path);
            if (root.LocalName != "svt" || root.SelectNodes("./*[local-name()='standardSVT']").Count != 1)
                throw new InvalidDataException("Expected an E-Sys SVT.");
            CheckHeaders(root);
            var ecus = root.SelectNodes("./*[local-name()='standardSVT']/*[local-name()='ecu']");
            int refs = 0;
            foreach (XmlElement ecu in ecus)
            {
                string label = ecu.GetAttribute("baseVariant");
                if (!Regex.IsMatch(label, "^[A-Z0-9_]{1,16}$")) label = "ECU";
                foreach (XmlNode part in ecu.SelectNodes(".//*[local-name()='partIdentification']"))
                {
                    if (Field(part,"processClass","^[A-Z0-9_]+$") != "CAFD") continue;
                    string id = Field(part,"id","^[0-9A-F]{8}$");
                    string key = id+"."+Version(part,"mainVersion")+"_"+Version(part,"subVersion")+"_"+Version(part,"patchVersion");
                    if (!expected.ContainsKey(key)) expected[key] = new List<string>();
                    expected[key].Add(label);
                    refs++;
                }
            }
            if (refs == 0 || refs != root.SelectNodes(".//*[local-name()='processClass' and normalize-space(.)='CAFD']").Count)
                throw new InvalidDataException("Could not account for all CAFD references in the SVT.");
            Lines.Add(String.Format("Module inventory  {0} modules, {1} CAFD references",ecus.Count,refs));
        }

        internal void CodingFiles(string folder)
        {
            var found = new Dictionary<string,long>();
            int unknown = 0, matched = 0, fwls = 0;
            foreach (FileInfo file in new DirectoryInfo(folder).GetFiles())
            {
                if (file.Extension.Equals(".fwl",StringComparison.OrdinalIgnoreCase))
                {
                    CheckIdentity(file.Name.Split('_')[0]);
                    fwls++;
                    continue;
                }
                var m = Ncd.Match(file.Name);
                if (!m.Success) { unknown++; continue; }
                string key = m.Groups[1].Value.ToUpperInvariant()+"."+m.Groups[2].Value+"_"+m.Groups[3].Value+"_"+m.Groups[4].Value;
                found[key] = found.ContainsKey(key) ? -1 : file.Length;
            }
            var details = new List<string>();
            bool hu = false;
            foreach (var pair in expected.OrderBy(x => x.Key))
            {
                long bytes;
                string status;
                if (!found.TryGetValue(pair.Key,out bytes)) status = "MISSING";
                else if (bytes < 0) status = "DUPLICATE";
                else if (bytes == 0) status = "EMPTY";
                else if (pair.Value.Count != 1) status = "SHARED CAFD";
                else {
                    status = "NAME MATCH";
                    matched++;
                    if (pair.Value[0] == "HU_NBT2") hu = true;
                }
                found.Remove(pair.Key);
                details.Add(String.Format("{0,-14} {1}   {2}",String.Join(", ",pair.Value),pair.Key,status));
            }
            Lines.Add(String.Format("Coding files      {0}/{1} unique versions matched, {2} extra or unknown",matched,expected.Count,found.Count+unknown));
            if (!hu) Lines.Add("Review required   No unique HU_NBT2 match");
            if (expected.Count < 2) Lines.Add("Review required   Too few versions for a vehicle snapshot");
            Lines.Add(String.Format("Identity          {0} FWL files. Check the car and run manually.",fwls));
            Lines.Add("");
            Lines.AddRange(details);
            Lines.Add("");
            Lines.Add("Matches check names and nonzero size only. Missing modules, contents,");
            Lines.Add("identity and restore suitability still require independent review.");
            Matched = matched == expected.Count && hu && matched > 1 && unknown == 0 && found.Count == 0;
        }

        internal static string Manifest(string dir)
        {
            var entries = new List<string>();
            using (var hash = SHA256.Create())
            {
                foreach (var path in Directory.GetFiles(dir,"*",SearchOption.AllDirectories).OrderBy(s=>s,StringComparer.Ordinal))
                {
                    string name = path.Substring(dir.Length+1);
                    if (name == "SHA256.txt") continue;
                    using (var input = File.OpenRead(path))
                        entries.Add(BitConverter.ToString(hash.ComputeHash(input)).Replace("-","")+"  "+name);
                }
            }
            return String.Join(Environment.NewLine,entries)+Environment.NewLine;
        }
    }
}
