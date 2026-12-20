using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvoBackup
{
    internal sealed class Window : Form
    {
        readonly Color navy = Color.FromArgb(19,35,55), blue = Color.FromArgb(11,94,182);
        readonly ComboBox projects = new ComboBox();
        readonly TextBox details = new TextBox();
        readonly Button start,open,verify,reload;
        readonly Label status;
        string folder = Reader.Root;
        bool busy;

        Label Heading(string title,int x,int y,int w,int h,float size,Color color)
        {
            var control = new Label { Text=title, ForeColor=color, BackColor=Color.Transparent,
                Font=new Font("Segoe UI",size,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft };
            control.SetBounds(x,y,w,h);
            Controls.Add(control);
            return control;
        }

        Button ActionButton(string title,int x,int y,int w,Color bg,Color fg,EventHandler click)
        {
            var button = new Button { Text=title, BackColor=bg, ForeColor=fg, FlatStyle=FlatStyle.Flat,
                Font=new Font("Segoe UI",10,FontStyle.Bold), Cursor=Cursors.Hand };
            button.SetBounds(x,y,w,40);
            button.FlatAppearance.BorderSize=0;
            button.Click += click;
            Controls.Add(button);
            return button;
        }

        internal Window()
        {
            Text="EVO Review   /   F82 coding backup";
            Font=new Font("Segoe UI",10);
            AutoScaleDimensions=new SizeF(96,96);
            AutoScaleMode=AutoScaleMode.Dpi;
            BackColor=Color.White;
            ClientSize=new Size(720,578);
            StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedSingle;
            MaximizeBox=false;
            var header=new Panel { BackColor=navy, Size=new Size(720,94) };
            Controls.Add(header);
            header.Controls.Add(Heading("F82   /   M4      •      ORIGINAL ID4",24,12,400,24,10,Color.FromArgb(134,205,255)));
            header.Controls.Add(Heading("Coding backup",24,36,410,44,21,Color.White));
            header.Controls.Add(Heading("READ ONLY    /    ENET",520,26,190,36,10,Color.White));
            Heading("E-Sys project",24,106,200,26,10,navy);
            projects.DropDownStyle=ComboBoxStyle.DropDownList;
            projects.SetBounds(24,138,388,32);
            Controls.Add(projects);
            Color light=Color.FromArgb(231,239,248);
            reload=ActionButton("Refresh",426,130,90,light,navy,delegate { LoadProjects(); });
            start=ActionButton("Start backup…",528,130,168,blue,Color.White,Start);
            status=Heading("",24,180,672,36,12,blue);
            details.Multiline=true;
            details.ReadOnly=true;
            details.ScrollBars=ScrollBars.Vertical;
            details.WordWrap=false;
            details.BorderStyle=BorderStyle.None;
            details.BackColor=Color.FromArgb(244,247,251);
            details.ForeColor=navy;
            details.Font=new Font("Consolas",10);
            details.SetBounds(24,222,672,238);
            Controls.Add(details);
            Heading(Reader.Root+@"\   •   Private vehicle data",24,464,680,38,10,navy);
            open=ActionButton("Open folder",24,512,150,light,navy,delegate {
                try { Process.Start("explorer.exe","\""+folder+"\""); }
                catch { status.Text="Could not open the output folder."; }
            });
            verify=ActionButton("Verify saved files…",188,512,194,light,navy,Verify);
            FormClosing += delegate(object sender,FormClosingEventArgs e) {
                if (busy && e.CloseReason == CloseReason.UserClosing) { e.Cancel=true; status.Text="Waiting for the current operation to finish…"; }
            };
            LoadProjects();
        }

        void LoadProjects()
        {
            projects.Items.Clear();
            try { projects.Items.AddRange(Reader.Projects()); } catch { }
            if (projects.Items.Count>0) projects.SelectedIndex=0;
            SetBusy(false);
            status.Text=start.Enabled ? "Offline   /   Select the project before starting" : "Offline   /   Check E-Sys and the F020 data path";
            details.Lines=new [] { "", "  01   FA     Vehicle order and factory build date",
                "  02   SVT    Module inventory and software references",
                "  03   NCD    Coding files for the CAFDs in the inventory",
                "  04   Check  File coverage and a SHA-256 manifest", "",
                "  Keep the original head unit installed. Close E-Sys first.",
                "  Each attempt gets a separate folder, including partial reads.", "",
                "  This saves coding data only. Firmware, maps, licenses and",
                "  personal settings require separate handling." };
        }

        void SetBusy(bool value)
        {
            busy=value;
            projects.Enabled=reload.Enabled=verify.Enabled=!value;
            start.Enabled=!value && projects.SelectedIndex>=0;
            open.Enabled=!value && Directory.Exists(folder);
        }

        async void Start(object sender, EventArgs e)
        {
            string project=(string)projects.SelectedItem;
            if (MessageBox.Show(this,"Start three E-Sys reads with "+project+"?\n\n"+
                "Confirm the original ID4 is installed, the car is parked and awake with stable power, and only your M4 is connected over ENET. Close other diagnostic tools and keep the same connection throughout.\n\n"+
                "Private files may contain the VIN. This first vehicle read is untested on this car.",
                "Confirm vehicle read",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            folder=Path.Combine(Reader.Root,DateTime.Now.ToString("yyyyMMdd_HHmmss",System.Globalization.CultureInfo.InvariantCulture)+"_"+Guid.NewGuid().ToString("N").Substring(0,8));
            string current=folder;
            SetBusy(true);
            details.Text="  "+current+"\r\n";
            try {
                bool ok=await Task.Run(()=>Reader.Read(project,current,step=>Invoke(new Action(delegate {
                    status.Text=step;
                    details.AppendText("  "+step+Environment.NewLine);
                }))));
                details.Text=File.ReadAllText(current+@"\Summary.txt");
                status.Text=ok ? "File names matched   /   Check coverage before use" : "Review required   /   Open this run for details";
            } catch { status.Text="Read incomplete   /   Check E-Sys, project and folder access"; }
            finally { SetBusy(false); }
        }

        async void Verify(object sender, EventArgs e)
        {
            using (var dialog=new FolderBrowserDialog { Description="Select a saved backup folder containing SHA256.txt",SelectedPath=folder,ShowNewFolderButton=false })
            {
                if (dialog.ShowDialog(this)!=DialogResult.OK) return;
                string selected=dialog.SelectedPath;
                if (!String.Equals(Path.GetDirectoryName(selected),Reader.Root,StringComparison.OrdinalIgnoreCase) ||
                    !File.Exists(selected+@"\SHA256.txt")) {
                    status.Text="Choose one backup directly inside Original_ID4.";
                    return;
                }
                folder=selected;
            }
            SetBusy(true);
            details.Clear();
            status.Text="Checking saved files offline…";
            try {
                bool same=await Task.Run(()=>File.ReadAllText(folder+@"\SHA256.txt")==Snapshot.Manifest(folder));
                status.Text=same ? "Files unchanged   /   Original read result below" : "Review required   /   Saved files differ from manifest";
                if (same) details.Text=File.ReadAllText(folder+@"\Summary.txt");
            } catch { status.Text="Could not verify saved files."; }
            finally { SetBusy(false); }
        }

        [STAThread]
        static void Main()
        {
            using (var guard=new Mutex(false,@"Local\EvoReviewF82Backup"))
            {
                try { if (!guard.WaitOne(0)) { MessageBox.Show("EVO Review backup is already open."); return; } }
                catch (AbandonedMutexException) {}
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Window());
            }
        }
    }
}
