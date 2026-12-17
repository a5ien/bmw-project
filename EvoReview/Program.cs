using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace EvoReview
{
    public sealed class ReviewWindow : Form
    {
        private const int MaxChars = 524288;
        private static readonly Color Ink = Color.FromArgb(22, 39, 60);
        private static readonly Color Muted = Color.FromArgb(76, 95, 118);
        private static readonly Color Blue = Color.FromArgb(18, 91, 191);
        private readonly TextBox target = new TextBox { CharacterCasing = CharacterCasing.Upper };
        private readonly TextBox input = new TextBox {
            Multiline = true, WordWrap = false, ScrollBars = ScrollBars.Both,
            Font = new Font("Consolas", 10), MaxLength = MaxChars, AcceptsReturn = true
        };
        private readonly Label[] values = new Label[6];
        private readonly CheckBox example = new CheckBox { Text = "Preview example", AutoSize = true };
        private readonly Timer debounce = new Timer { Interval = 180 };
        private readonly Label mode = Caption("", 10, true);
        private const string ExampleVin = "WBS00000000001234";
        private const string ExampleText = "HU_NBT2[DiagAddress=99]\r\nVIN: WBS00000000005678\r\n" +
            "Software: NBTevo_X00000A\r\nB7F87A: stored\r\nAppID 323(0x143)\r\n" +
            "UpgradeIndex 1\r\nFSCStatus canceled\r\nFSCCertStatus accepted";

        private static Label Caption(string text, float size, bool bold)
        {
            return new Label {
                Text = text, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = bold ? Ink : Muted, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Button ActionButton(string text, EventHandler action)
        {
            var button = new Button {
                Text = text, BackColor = Blue, ForeColor = Color.White, AutoSize = true,
                FlatStyle = FlatStyle.Flat, Padding = new Padding(10, 3, 10, 3), Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += action;
            return button;
        }

        private static TableLayoutPanel Column(params int[] heights)
        {
            var panel = new TableLayoutPanel {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = heights.Length,
                BackColor = Color.White, Padding = new Padding(18), Margin = new Padding(6)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (int height in heights)
                panel.RowStyles.Add(height == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
            return panel;
        }

        public ReviewWindow()
        {
            Text = "EVO Review  /  F82";
            Font = new Font("Segoe UI", 10);
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(234, 239, 246);
            ClientSize = new Size(1024, 704);
            MinimumSize = new Size(940, 730);
            StartPosition = FormStartPosition.CenterScreen;
            var header = Caption("EVO Review     /     2016 M4    +    Harman 65126841693", 15, true);
            header.BackColor = Ink;
            header.ForeColor = Color.White;
            header.Padding = new Padding(22, 0, 0, 0);
            header.Dock = DockStyle.Top;
            header.Height = 68;
            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(14) };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(body);
            Controls.Add(header);

            var left = Column(42, 28, 39, 28, 52, 0, 48);
            body.Controls.Add(left, 0, 0);
            left.Controls.Add(Caption("Head unit report", 16, true));
            left.Controls.Add(Caption("Your M4 VIN   /   optional, 17 characters", 10, false));
            target.Dock = DockStyle.Fill;
            left.Controls.Add(target);
            left.Controls.Add(Caption("Donor diagnostic text", 11, true));
            left.Controls.Add(Caption("Paste a single HU_NBT2 report or open a text log. Include the VIN, NBTevo_ build and FSC status lines when available.", 10, false));
            input.Dock = DockStyle.Fill;
            left.Controls.Add(input);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var open = ActionButton("Open report", OpenReport);
            example.Margin = new Padding(18, 10, 0, 0);
            actions.Controls.Add(open);
            actions.Controls.Add(example);
            left.Controls.Add(actions);

            var right = Column(42, 30, 56, 56, 56, 56, 56, 56, 0, 48);
            body.Controls.Add(right, 1, 0);
            right.Controls.Add(Caption("Review", 16, true));
            right.Controls.Add(mode);
            string[] headings = { "Target VIN", "Reported VIN", "VIN comparison", "Software build", "Component protection   /   B7F87A", "CarPlay FSC   /   0x143" };
            for (int i = 0; i < headings.Length; i++)
            {
                var row = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
                var title = Caption(headings[i], 9, false);
                title.Height = 22;
                title.Dock = DockStyle.Top;
                values[i] = Caption("", 12, true);
                row.Controls.Add(values[i]);
                row.Controls.Add(title);
                right.Controls.Add(row);
            }
            right.Controls.Add(Caption("VIN comparison alone cannot confirm pairing. A stored fault may be historical. The exported summary includes only the last four VIN characters and omits the raw log.", 10, false));
            var save = ActionButton("Save masked summary", SaveSummary);
            right.Controls.Add(save);

            string savedVin = "", savedText = "";
            example.CheckedChanged += delegate {
                if (example.Checked) { savedVin = target.Text; savedText = input.Text; }
                target.ReadOnly = input.ReadOnly = example.Checked;
                open.Enabled = !example.Checked;
                target.Text = example.Checked ? ExampleVin : savedVin;
                input.Text = example.Checked ? ExampleText : savedText;
                RefreshReview();
            };
            debounce.Tick += delegate { RefreshReview(); };
            target.TextChanged += QueueReview;
            input.TextChanged += QueueReview;
            FormClosed += delegate { debounce.Dispose(); };
            RefreshReview();
        }

        private void QueueReview(object sender, EventArgs args)
        {
            debounce.Stop();
            debounce.Start();
        }

        private HeadUnitReport RefreshReview()
        {
            debounce.Stop();
            var report = new HeadUnitReport(input.Text, target.Text);
            mode.Text = example.Checked ? "EXAMPLE    /    Synthetic data" : "OFFLINE    /    Report text only";
            mode.ForeColor = example.Checked ? Color.DarkOrange : Blue;
            values[0].Text = report.TargetVin;
            values[1].Text = report.ReportVin;
            values[2].Text = report.Comparison;
            values[3].Text = report.Build;
            values[4].Text = report.Fault;
            values[5].Text = report.CarPlay;
            return report;
        }

        private void OpenReport(object sender, EventArgs args)
        {
            using (var picker = new OpenFileDialog { Filter = "Text reports|*.txt;*.log", Title = "Open one head unit report" })
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var file = File.OpenRead(picker.FileName))
                    using (var reader = new StreamReader(file, new UTF8Encoding(false, true), true))
                    {
                        if (file.Length > MaxChars) throw new InvalidDataException("Select a log up to 512 KiB.");
                        string text = reader.ReadToEnd();
                        if (text.IndexOf('\0') >= 0) throw new InvalidDataException("Select a plain text report.");
                        input.Text = text;
                    }
                    RefreshReview();
                }
                catch (Exception error) { MessageBox.Show(this, error.Message, "Unable to read report"); }
            }
        }

        private void SaveSummary(object sender, EventArgs args)
        {
            using (var picker = new SaveFileDialog {
                FileName = example.Checked ? "EVO-example.txt" : "EVO-review.txt",
                Filter = "Text summary|*.txt", OverwritePrompt = true
            })
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                try { File.WriteAllText(picker.FileName, RefreshReview().Summary(example.Checked)); }
                catch (Exception error) { MessageBox.Show(this, error.Message, "Unable to save summary"); }
            }
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ReviewWindow());
        }
    }
}
