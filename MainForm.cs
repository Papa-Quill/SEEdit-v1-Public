using SEEdit.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using JRPC_Client;
using XDevkit;
using System.Linq.Expressions;

namespace SEEdit
{
    public partial class MainForm : Form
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

        private IXboxConsole jtag;
        private bool IsConnected = false;
        public MainForm()
        {
            InitializeComponent();
            if (Settings.Default.LightTheme)
            {
                BtnTheme_Click(null, EventArgs.Empty);
            }
            Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 15, 15));
        }

        private DateTime lastEscapeKeyPress = DateTime.MinValue;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape:
                case Keys.Control | Keys.W:
                    if ((DateTime.Now - lastEscapeKeyPress).TotalMilliseconds < 500)
                    {
                        BtnClose.PerformClick();
                        return true;
                    }
                    lastEscapeKeyPress = DateTime.Now;
                    return true;

                case Keys.Enter:
                    if (TextBoxCommand.Focused)
                    {
                        BtnSendCommand.PerformClick();
                        return true;
                    }
                    return true;

                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e) => Close();
        private void BtnMinimize_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;

        bool TryGetTitle(out uint titleID)
        {
            titleID = 0;
            if (!IsConnected) { HandleDisconnectedState(); TextBoxCommand.Text = "TRYGETTITLE"; return false; }
            try { titleID = jtag.XamGetCurrentTitleId(); return true; }
            catch { MessageBox.Show("Not connected"); return false; }
        }

        #region Game offsets and dictionary
        const uint TOB = 0x8609A848;
        const uint L4D2Offset = 0x86BCDDB0;
        const uint L4D1Offset = 0x8642C2B8;
        const uint PortalOffset = 0x82D06DA8;
        const uint CSGOOffset = 0x86A1A330;

        private readonly Dictionary<string, uint[]> GameOffsets = new Dictionary<string, uint[]>
        {
            {"The Orange Box", new uint[] {TOB}},
            {"Left 4 Dead 2", new uint[] {L4D2Offset, 0, 0}},
            {"Left 4 Dead", new uint[] {L4D1Offset, 0, 0}},
            {"Portal 2", new uint[] {PortalOffset, 0, 0}},
            {"CS:GO", new uint[] {CSGOOffset, 0, 0}}
        };
        #endregion

        private bool IsValidGame(uint titleID)
        {
            var name = GetGameNameFromTitleId(titleID);
            return GameOffsets.ContainsKey(name);
        }

        private async Task CallGameCommand(string command)
        {
            if (!TryGetTitle(out var id)) return;
            if (!IsValidGame(id)) { MessageBox.Show("No valid game detected. Current title ID is " + id + "."); return; }
            var offsets = GameOffsets[CurrentGame];
            if (CurrentGame == "The Orange Box")
                await Task.Run(() => jtag.Call<uint>(offsets[0], new object[] { command }));
            else
                await Task.Run(() => jtag.CallVoid(offsets[0], new object[] { 0, command, 0 }));
        }

        public async Task ExecuteCommand(string command) => await CallGameCommand(command);

        private async void ProcessClipboard()
        {
            if (!TryGetTitle(out var id)) return;
            if (!IsValidGame(id)) { MessageBox.Show($"No valid game detected. Current title ID is {id}."); return; }
            foreach (var line in Clipboard.GetText().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None).Where(l => !string.IsNullOrWhiteSpace(l))) await ExecuteCommand(line);
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == Keys.Shift)
            {
                using (var inputDialog = new FormUserInputDialog())
                {
                    if (inputDialog.ShowDialog() == DialogResult.OK)
                    {
                        LabelGame.Text = "Waiting...";
                        string userInput = inputDialog.TextBoxManualIP.Text;

                        if (!Regex.IsMatch(userInput, @"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b"))
                        {
                            MessageBox.Show("Invalid IP address format. Please enter a valid IPv4 address.");
                            return;
                        }

                        Settings.Default.ManualIP = userInput;
                        Settings.Default.Save();

                        bool isConnected = await Task.Run(() => jtag.Connect(out jtag, userInput));
                        if (isConnected)
                            ConnectionSuccess();
                        else
                            ConnectionUnsuccessful(true);

                        return;
                    }
                }
            }
            else
            {
                try
                {
                    LabelConnectionStatus.Text = "Status: Connecting...";
                    bool isConnected = await Task.Run(() => jtag.Connect(out jtag));
                    if (isConnected)
                        ConnectionSuccess();
                    else
                        ConnectionUnsuccessful(false);
                }
                catch
                {
                    ConnectionUnsuccessful(false);
                }
            }
        }

        #region Timer and connection status
        private Timer TimerTitleID;
        private string CurrentGame = "Unknown";
        private string LastGame;
        private void InitializeTimer()
        {
            TimerTitleID = new Timer { Interval = 5000 };
            TimerTitleID.Tick += Timer_Tick;
            TimerTitleID.Start();
            UpdateTitleId();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (IsConnected)
            {
                try
                { UpdateTitleId(); }
                catch
                { HandleDisconnectedState(); TextBoxCommand.Text = "TIMERTICK"; }
            }
        }

        private void UpdateTitleId()
        {
            uint titleId = jtag.XamGetCurrentTitleId();

            if (GetGameNameFromTitleId(titleId) == "Unknown" && LastGame != string.Empty)
                return;
            else
                CurrentGame = GetGameNameFromTitleId(titleId);
            UpdateLabelText(titleId);
        }

        private string GetGameNameFromTitleId(uint titleId)
        {
            switch (titleId)
            {
                case 0xFFFE07D1:
                    return "Dashboard";
                case 0x4541080F:
                    LastGame = "The Orange Box";
                    return "The Orange Box";
                case 0x454108D4:
                    LastGame = "Left 4 Dead 2";
                    return "Left 4 Dead 2";
                case 0x45410830:
                    LastGame = "Left 4 Dead";
                    return "Left 4 Dead";
                case 0x45410912:
                    LastGame = "Portal 2";
                    return "Portal 2";
                case 0x5841125A:
                    LastGame = "CS:GO";
                    return "CS:GO";
                default:
                    return "Unknown";
            }
        }

        private void UpdateLabelText(uint titleId)
        {
            if (LabelGame.InvokeRequired)
            {
                LabelGame.Invoke(new MethodInvoker(delegate { UpdateLabelText(titleId); }));
            }
            else
            {
                LabelGame.Text = $"Title ID: 0x{titleId:X} ({CurrentGame})";
            }
        }

        private void HandleDisconnectedState()
        {
            try
            {
                TimerTitleID.Stop();
            }
            catch
            {
                MessageBox.Show("Timer not initialized. Please message papaquill on Discord if you see this message.");
            }


            CurrentGame = "";
            LabelGame.Text = "Waiting...";
            LabelConnectionStatus.Text = "Status: Disconnected";
            if (IsConnected)
                MessageBox.Show("Disconnected from console.");
            else
                MessageBox.Show("Connect to a console first.\nHold shift while clicking connect to input a manual IPv4");
            IsConnected = false;
        }
        #endregion

        private void ConnectionSuccess()
        {
            IsConnected = true;
            LabelConnectionStatus.Text = "Status: Connected!";
            jtag.XNotify($"SE Edit v1.0.1 Connected!");
            InitializeTimer();
        }

        private void ConnectionUnsuccessful(bool IsManualConnection)
        {
            if (IsManualConnection)
                MessageBox.Show("Connection Unsuccessful! Check IP Address and Connection!");
            else
                MessageBox.Show("Connection Unsuccessful! Check Default Console!");
            CurrentGame = string.Empty;
            LabelGame.Text = "Waiting...";
            LabelConnectionStatus.Text = "Status: Disconnected";
            IsConnected = false;
        }

        private async void BtnSendCommand_Click(object sender, EventArgs e) => await CallGameCommand(TextBoxCommand.Text);

        private async void BtnSendChat_Click(object sender, EventArgs e) => await ExecuteCommand($"say \"{TextBoxCommand.Text}\"");
        private async void BtnEnableCheats_Click(object sender, EventArgs e) => await CallGameCommand("sv_cheats 1");

        private void BtnShutdown_Click(object sender, EventArgs e)
        {
            if (!IsConnected) { HandleDisconnectedState(); return; }
            if (MessageBox.Show("Are you sure you want to shut down your console?", "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            jtag.ShutDownConsole();
            IsConnected = false;
            LabelConnectionStatus.Text = "Status: Disconnected";
        }

        private void BtnRebootCold_Click(object sender, EventArgs e)
        {
            if (!IsConnected) { HandleDisconnectedState(); return; }
            if (MessageBox.Show("Are you sure you want to cold reboot your console?", "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            jtag.Reboot(null, null, null, XboxRebootFlags.Cold);
        }
        private void BtnRebootWarm_Click(object sender, EventArgs e)
        {
            if (!IsConnected) { HandleDisconnectedState(); return; }
            if (MessageBox.Show("Are you sure you want to warm reboot your console?", "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            jtag.Reboot(null, null, null, XboxRebootFlags.Warm);
        }

        private void BtnSendXNotify_Click(object sender, EventArgs e)
        {
            if (!IsConnected) { HandleDisconnectedState(); return; }
            jtag.XNotify(TextBoxCommand.Text);
        }

        bool LightTheme = false;
        private void BtnTheme_Click(object sender, EventArgs e)
        {
            LightTheme = !LightTheme;
            Settings.Default.LightTheme = LightTheme;
            Settings.Default.Save();
            if (LightTheme)
            {
                ApplyTheme(
                    Color.FromArgb(200,200,200), Color.FromArgb(230,230,230), Color.FromArgb(220,220,220), Color.FromArgb(234,154,151),
                    Color.Black, Color.FromArgb(200,200,200), Color.FromArgb(180,180,180), Color.FromArgb(160,160,160), Color.FromArgb(230,230,230));
            }
            else
            {
                ApplyTheme(
                    Color.FromArgb(16,16,20), Color.FromArgb(26,26,32), Color.FromArgb(20,20,26), Color.Cyan,
                    Color.White, Color.FromArgb(20,20,26), Color.FromArgb(26,26,32), Color.FromArgb(30,30,36), Color.FromArgb(60,60,66));
            }
        }

        void ApplyTheme(Color back, Color mainPanel, Color header, Color headerUnderline, Color fg, Color btnBg, Color btnHover, Color btnDown, Color btnOutline)
        {
            BackColor = back;
            MainPanel.BackColor = mainPanel;
            PanelHeader.BackColor = header;
            PanelHeaderUnderline.BackColor = headerUnderline;
            var buttons = new[] { BtnClose, BtnConnect, BtnEnableCheats, BtnSendClipboard, BtnMinimize, BtnRebootCold, BtnRebootWarm, BtnSendChat, BtnSendCommand, BtnSendXNotify, BtnShutdown, BtnTheme };
            foreach (var b in buttons)
            {
                b.BackColor = btnBg;
                b.FlatAppearance.MouseOverBackColor = btnHover;
                b.FlatAppearance.MouseDownBackColor = btnDown;
                b.FlatAppearance.BorderColor = btnOutline;
                b.ForeColor = fg;
            }
            TextBoxCommand.BackColor = btnBg;
            TextBoxCommand.ForeColor = fg;
            var labels = new[] { LabelAuthor, LabelGame, LabelVersion, LabelConnectionStatus, LabelTitle };
            foreach (var l in labels) l.ForeColor = fg;
        }

        private void BtnSendClipboard_Click(object sender, EventArgs e)
        {
            try { ProcessClipboard(); }
            catch { MessageBox.Show("Not connected"); }
        }

        private async void BtnFileFromPC_Click(object sender, EventArgs e)
        {
            if (!TryGetTitle(out var id)) return;
            if (!IsValidGame(id)) { MessageBox.Show($"No valid game detected. Current title ID is {id}."); return; }
            using (var openFileDialog = new OpenFileDialog { Filter = "All files (*.*)|*.*", RestoreDirectory = true })
            {
                if (openFileDialog.ShowDialog() != DialogResult.OK) return;
                foreach (var line in File.ReadAllLines(openFileDialog.FileName).Where(l => !string.IsNullOrWhiteSpace(l))) await ExecuteCommand(line);
            }
        }
    }
}