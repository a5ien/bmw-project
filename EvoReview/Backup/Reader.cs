using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace EvoBackup
{
    internal static class Reader
    {
        internal const string Root = @"C:\BMW\Backups\Original_ID4";
        internal const string Home = @"C:\EC-Apps\E-Sys";
        internal const string Target = @"^F020_[0-9]{2}_[0-9]{2}_[0-9]{3}_V_[0-9]{3}_[0-9]{3}_[0-9]{3}\z";
        internal static string[] Projects()
        {
            if (!File.Exists(Home+@"\E-Sys.bat")) throw new FileNotFoundException();
            string path = File.ReadLines(Home+@"\config\Esys.properties")
                .Single(x => x.StartsWith("Path.PsdzHome=")).Split('=')[1].Replace(@"\:",":").Replace(@"\\",@"\");
            return Directory.GetDirectories(Path.Combine(path,@"psdzdata\mainseries\F020"))
                .Select(p => Path.GetFileName(p)).Where(x => Regex.IsMatch(x,Target))
                .OrderByDescending(x => x,StringComparer.Ordinal).ToArray();
        }

        internal static bool EsysOpen()
        {
            foreach (string name in new [] { "java","javaw","E-Sys" })
                foreach (var p in Process.GetProcessesByName(name))
                    using(p) {
                        try {
                            if (name=="E-Sys" || p.MainWindowTitle.Contains("E-Sys") ||
                                p.MainModule.FileName.StartsWith(Home+@"\",StringComparison.OrdinalIgnoreCase)) return true;
                        } catch (InvalidOperationException) {} // process has exited
                        catch (System.ComponentModel.Win32Exception) { return true; }
                    }
            return false;
        }

        internal static string Arguments(int step, string dir)
        {
            string connection = " -connection "+dir+@"\connection.properties -out "+dir;
            switch (step)
            {
                case 0: return "-readfa"+connection+@"\FA.xml";
                case 1: return "-readsvt"+connection+@"\SVT.xml";
                case 2: return "-readNcd "+dir+@"\SVT.xml"+connection+@"\NCD";
                default: throw new ArgumentOutOfRangeException();
            }
        }

        private static int Execute(int step, string dir)
        {
            // Only generated paths with shell-safe characters may reach the batch file.
            if (!Regex.IsMatch(dir, "^"+Regex.Escape(Root+@"\")+@"[0-9]{8}_[0-9]{6}_[a-f0-9]{8}\z"))
                throw new InvalidDataException("Invalid output location.");
            if (EsysOpen()) throw new InvalidDataException("Close E-Sys before a read. Check for another active session.");
            var info = new ProcessStartInfo {
                FileName = Path.Combine(Environment.SystemDirectory,"cmd.exe"),
                Arguments = "/d /c E-Sys.bat "+Arguments(step,dir),
                WorkingDirectory = Home, UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true
            };
            using (var p = Process.Start(info))
            {
                // Drain both streams. E-Sys output can include private identifiers.
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                p.WaitForExit();
                return p.ExitCode;
            }
        }

        internal static bool Read(string project,string dir,Action<string> update)
        {
            if (!Projects().Contains(project)) throw new InvalidDataException("Check the installed F020 projects.");
            return Capture(project,dir,Execute,update);
        }

        internal static bool Capture(string project,string dir,Func<int,string,int> run,Action<string> update)
        {
            if (!Regex.IsMatch(project,Target) || Directory.Exists(dir)) throw new InvalidDataException("Select an installed project and fresh folder.");
            Directory.CreateDirectory(dir+@"\NCD");
            var snapshot = new Snapshot();
            var log = snapshot.Lines;
            log.Add("Original ID4  /  "+project);
            log.Add(DateTimeOffset.Now.ToString("O",CultureInfo.InvariantCulture));
            string stage = "Preparing files";
            bool finished = false;
            try
            {
                string config = "PROJECT="+project+"\r\nVEHICLEINFO=F020\r\nCONNECTION=vin\r\nGATEWAY_VIN=AUTODETECT\r\nREAD_VEHICLE_CONNECTION_PARAMETER=on\r\n";
                File.WriteAllText(dir+@"\connection.properties",config,Encoding.ASCII);
                string[] steps = {"Reading vehicle order", "Reading module inventory", "Reading coding files"};
                for (int i=0; i<steps.Length; i++)
                {
                    stage = steps[i];
                    update(stage+" ...");
                    int code = run(i,dir);
                    if (code != 0) throw new InvalidDataException("E-Sys exit code "+code+". Check the local E-Sys log.");
                    if (i == 0) snapshot.VehicleOrder(dir+@"\FA.xml");
                    if (i == 1) snapshot.Modules(dir+@"\SVT.xml");
                    if (i == 2) snapshot.CodingFiles(dir+@"\NCD");
                }
                finished = true;
            }
            catch (Exception e)
            {
                log.Add("Stopped during "+stage+".");
                log.Add(e is InvalidDataException ? e.Message : "Check files and E-Sys logs locally. "+e.GetType().Name);
            }
            bool matched = finished && snapshot.Matched;
            log.Insert(0,matched ? "File names matched | review before use" : "Incomplete or uncertain | review required");
            File.WriteAllLines(dir+@"\Summary.txt",log);
            File.WriteAllText(dir+@"\SHA256.txt",Snapshot.Manifest(dir));
            return matched;
        }
    }
}
