using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace EvoBackup
{
    // Tests always inject a synthetic reader. No E-Sys process or vehicle connection.
    internal static class Tests
    {
        const string project="F020_26_07_530_V_004_000_000";
        const string fa="<faList><fa><header vinLong='TEST001'/><standardFA typeKey='TEST' timeCriteria='0316'/></fa></faList>";
        const string ncd=@"\NCD\CAFD_00001EF6.caf.006_025_106.ncd";
        static string Ecu(string name,string id)
        {
            return "<ecu baseVariant='"+name+"'><standardSVK><partIdentification><processClass>CAFD</processClass><id>"+id+
                "</id><mainVersion>006</mainVersion><subVersion>25</subVersion><patchVersion>106</patchVersion></partIdentification></standardSVK></ecu>";
        }

        static void Require(bool condition, string name)
        {
            if (!condition) throw new Exception("Offline test failed "+name);
        }

        [STAThread]
        static void Main()
        {
            string root=Path.Combine("bin","fixtures_"+Guid.NewGuid().ToString("N"));
            string[] scenarios={"valid","empty","wrongVersion","missing","shared","extra","duplicate","foreign","malformed","badFA","DTD","noHU","single","failedFA","failedSVT","failedNCD"};
            foreach (string scenario in scenarios)
            {
                string dir=Path.Combine(root,scenario);
                int calls=0;
                bool result=Reader.Capture(project,dir,delegate(int step,string path) {
                    Require(step==calls++ && path==dir,"order");
                    if (scenario=="failed"+new[]{"FA","SVT","NCD"}[step]) return 3;
                    if (step==0) File.WriteAllText(path+@"\FA.xml",scenario=="badFA" ? "<fa/>" : scenario=="DTD" ? "<!DOCTYPE faList>"+fa : fa);
                    if (step==1) {
                        string hu=Ecu(scenario=="noHU"?"OTHER":"HU_NBT2","00001EF6");
                        string ecu=Ecu("TEST","0000000F");
                        File.WriteAllText(path+@"\SVT.xml",scenario=="malformed"?"<svt>":
                            "<svt xmlns='urn:test'><standardSVT>"+hu+(scenario=="single"?"":ecu)+(scenario=="shared"?ecu:"")+"</standardSVT></svt>");
                    }
                    if (step==2) {
                        if (scenario!="missing") File.WriteAllText(path+(scenario=="wrongVersion"?ncd.Replace("106","105"):ncd),scenario=="empty"?"":"example");
                        if (scenario!="single") File.WriteAllText(path+@"\NCD\0000000f.caf.006 025 106.ncd","example");
                        if (scenario=="extra") File.WriteAllText(path+@"\NCD\unknown.ncd","example");
                        if (scenario=="duplicate") File.WriteAllText(path+ncd.Replace("CAFD_",""),"example");
                        File.WriteAllText(path+@"\NCD\"+(scenario=="foreign"?"TEST002":"TEST001")+"_example.fwl","example");
                    }
                    return 0;
                },delegate {});
                Require(result==(scenario=="valid"),scenario);
                Require(calls==(("failedFA badFA DTD".Contains(scenario))?1:("failedSVT malformed".Contains(scenario))?2:3),scenario+" stop");
                Require(!File.ReadAllText(dir+@"\Summary.txt").Contains("TEST00"),"summary privacy");
                string manifest=File.ReadAllText(dir+@"\SHA256.txt");
                Require(manifest==Snapshot.Manifest(dir),"integrity");
                File.AppendAllText(dir+@"\Summary.txt","change");
                Require(manifest!=Snapshot.Manifest(dir),"tamper");
                Console.WriteLine("PASS "+scenario);
            }
            Require(Reader.Arguments(0,"X")==@"-readfa -connection X\connection.properties -out X\FA.xml","FA command");
            Require(Reader.Arguments(1,"X")==@"-readsvt -connection X\connection.properties -out X\SVT.xml","SVT command");
            Require(Reader.Arguments(2,"X")==@"-readNcd X\SVT.xml -connection X\connection.properties -out X\NCD","NCD command");
            foreach (string candidate in new [] {project,project+"_DIRECT","bad&name"})
            {
                bool rejected=false;
                try { Reader.Capture(candidate,candidate==project ? root : root+"bad", delegate {throw new Exception("unexpected call");},delegate {}); }
                catch (InvalidDataException) {rejected=true;}
                Require(rejected,"overwrite or project guard");
            }
            Console.WriteLine("PASS command allowlist, project and folder guards");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var form=new Window())
            using (var image=new Bitmap(form.Width,form.Height))
            {
                form.Opacity=0;
                form.ShowInTaskbar=false;
                form.Show();
                form.Refresh();
                form.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));
                Require(image.GetPixel(20,65).R<100,"window header");
                image.Save(@"bin\window.png");
            }
            Console.WriteLine("PASS offline window render");
        }
    }
}
