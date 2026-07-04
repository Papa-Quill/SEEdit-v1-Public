using SEEdit.Properties;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SEEdit
{
    public partial class FormUserInputDialog : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        // Form dragging method
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        private void MoveWindow(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }

        public FormUserInputDialog()
        {
            InitializeComponent();
            Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 15, 15));
            TextBoxManualIP.Text = Settings.Default.ManualIP;
            if (Settings.Default.LightTheme)
            {
                ApplyTheme(
                    Color.FromArgb(200, 200, 200), Color.FromArgb(230, 230, 230), Color.FromArgb(220, 220, 220), Color.FromArgb(234, 154, 151),
                    Color.Black, Color.FromArgb(200, 200, 200), Color.FromArgb(180, 180, 180), Color.FromArgb(160, 160, 160), Color.FromArgb(230, 230, 230));
            }
        }

        void ApplyTheme(Color back, Color mainPanel, Color header, Color headerUnderline, Color fg, Color btnBg, Color btnHover, Color btnDown, Color btnOutline)
        {
            BackColor = back;
            MainPanel.BackColor = mainPanel;
            PanelHeader.BackColor = header;
            PanelHeaderUnderline.BackColor = headerUnderline;
            var buttons = new[] { BtnCancel, BtnAccept };
            foreach (var b in buttons)
            {
                b.BackColor = btnBg;
                b.FlatAppearance.MouseOverBackColor = btnHover;
                b.FlatAppearance.MouseDownBackColor = btnDown;
                b.FlatAppearance.BorderColor = btnOutline;
                b.ForeColor = fg;
            }
            TextBoxManualIP.BackColor = btnBg;
            TextBoxManualIP.ForeColor = fg;
            var labels = new[] { LabelTitle };
            foreach (var l in labels) l.ForeColor = fg;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape:
                case Keys.Control | Keys.W:
                    BtnCancel.PerformClick();
                    return true;

                case Keys.Enter:
                    BtnAccept.PerformClick();
                    return true;

                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel; Close();
        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(TextBoxManualIP.Text, @"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b"))
            {
                MessageBox.Show("Invalid IP address format. Please enter a valid IPv4 address.");
                return;
            }
            Settings.Default.ManualIP = TextBoxManualIP.Text;
            DialogResult = DialogResult.OK; Close();
        }
    }
}
