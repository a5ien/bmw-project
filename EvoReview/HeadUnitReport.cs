using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace EvoReview
{
    public sealed class HeadUnitReport
    {
        private const string VinPattern = @"[A-HJ-NPR-Z0-9]{17}";
        private const RegexOptions Flags = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        private readonly HashSet<string> vins = new HashSet<string>();
        private readonly HashSet<string> builds = new HashSet<string>();
        private readonly HashSet<string> carPlay = new HashSet<string>();
        private readonly bool faultMentioned;
        private readonly string target;

        public HeadUnitReport(string text, string targetVin)
        {
            target = targetVin.Trim().ToUpperInvariant();
            foreach (Match match in Regex.Matches(text,
                @"(?m)^[ \t]*(?:(?:HU|Head unit|Donor)[ \t_-]+)?VIN\b[ \t:=]+(" + VinPattern + @")\b", Flags))
                vins.Add(match.Groups[1].Value.ToUpperInvariant());

            foreach (Match match in Regex.Matches(text, @"\bNBTevo_([A-Z][0-9][A-Z0-9]{3,14})\b", Flags))
                builds.Add("NBTevo_" + match.Groups[1].Value.ToUpperInvariant());

            faultMentioned = Regex.IsMatch(text, @"\b(?:0x)?B7F87A\b", Flags);
            bool inCarPlay = false;
            foreach (string line in Regex.Split(text, @"\r\n?|\n"))
            {
                if (line.IndexOf("[DiagAddress", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    Regex.IsMatch(line, @"^\s*(?:AppID\b|Application\s*(?:ID|Number)\b|HU_\w+\b)", Flags))
                {
                    inCarPlay = Regex.IsMatch(line,
                        @"^\s*(?:AppID|Application\s*(?:ID|Number))\b[ \t:=]+(?:323(?:\s*\(0x0*143\))?|0x0*143|0143)\s*$", Flags);
                }
                if (!inCarPlay) continue;
                Match status = Regex.Match(line,
                    @"^\s*FSCStatus\b[ \t:=]+(accepted|rejected|cancelled|canceled|not imported|not available|invalid|disabled)\s*$", Flags);
                if (status.Success)
                {
                    carPlay.Add(status.Groups[1].Value.ToLowerInvariant().Replace("cancelled", "canceled"));
                    inCarPlay = false;
                }
            }
        }

        private static string SingleValue(HashSet<string> items)
        {
            if (items.Count == 0) return "Unknown";
            if (items.Count > 1) return "Conflicting entries";
            return string.Join("", items);
        }

        private static string Mask(string vin)
        {
            return "Ending in " + vin.Substring(13);
        }

        public string TargetVin
        {
            get
            {
                if (target.Length == 0) return "Not entered";
                return Regex.IsMatch(target, "^" + VinPattern + "$") ? Mask(target) : "Invalid VIN format";
            }
        }
        public string ReportVin { get { return vins.Count == 1 ? Mask(SingleValue(vins)) : SingleValue(vins); } }
        public string Comparison
        {
            get
            {
                if (vins.Count != 1 || !Regex.IsMatch(target, "^" + VinPattern + "$")) return "Comparison unavailable";
                return vins.Contains(target) ? "VIN strings match" : "VIN strings differ";
            }
        }
        public string Build { get { return SingleValue(builds); } }
        public string Fault { get { return faultMentioned ? "Code found - check fault status" : "No evidence in text"; } }
        public string CarPlay { get { return SingleValue(carPlay); } }

        public string Summary(bool demo)
        {
            var output = new StringBuilder();
            if (demo) output.AppendLine("DEMO - synthetic example");
            output.AppendLine("F82 M4 | NBT EVO retrofit review");
            output.AppendLine("Planned donor part (from notes): 65126841693");
            output.AppendLine("Target VIN: " + TargetVin);
            output.AppendLine("Report VIN: " + ReportVin);
            output.AppendLine("Comparison: " + Comparison);
            output.AppendLine("Software build: " + Build);
            output.AppendLine("B7F87A: " + Fault);
            output.AppendLine("CarPlay FSC (0x143): " + CarPlay);
            output.AppendLine();
            output.AppendLine("VIN equality alone cannot confirm Trusted VIN pairing.");
            output.AppendLine("Check live fault status and feature eligibility with BMW diagnostics.");
            output.AppendLine();
            output.AppendLine("Service request");
            output.AppendLine("Can you confirm eligibility for authorized pairing of this used NBT EVO");
            output.AppendLine("to a 2016 F82 M4 with factory EVO ID4 and the original 8.8-inch APIX1 screen?");
            output.AppendLine("Please confirm any work needed before first power-up, power support,");
            output.AppendLine("and whether navigation and CarPlay authorizations are included.");
            return output.ToString();
        }
    }
}
