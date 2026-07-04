namespace SEEdit
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.BtnClose = new System.Windows.Forms.Button();
            this.BtnConnect = new System.Windows.Forms.Button();
            this.BtnMinimize = new System.Windows.Forms.Button();
            this.PanelHeader = new System.Windows.Forms.Panel();
            this.LabelConnectionStatus = new System.Windows.Forms.Label();
            this.LabelTitle = new System.Windows.Forms.Label();
            this.BtnTheme = new System.Windows.Forms.Button();
            this.PanelHeaderUnderline = new System.Windows.Forms.Panel();
            this.TextBoxCommand = new System.Windows.Forms.TextBox();
            this.BtnSendCommand = new System.Windows.Forms.Button();
            this.BtnRebootCold = new System.Windows.Forms.Button();
            this.BtnRebootWarm = new System.Windows.Forms.Button();
            this.BtnSendChat = new System.Windows.Forms.Button();
            this.BtnEnableCheats = new System.Windows.Forms.Button();
            this.BtnShutdown = new System.Windows.Forms.Button();
            this.BtnSendXNotify = new System.Windows.Forms.Button();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.BtnSendClipboard = new System.Windows.Forms.Button();
            this.LabelVersion = new System.Windows.Forms.Label();
            this.LabelAuthor = new System.Windows.Forms.Label();
            this.LabelGame = new System.Windows.Forms.Label();
            this.ConnectToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SendCommandTooltip = new System.Windows.Forms.ToolTip(this.components);
            this.PanelHeader.SuspendLayout();
            this.MainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnClose
            // 
            this.BtnClose.AccessibleName = "BtnClose";
            this.BtnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnClose.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnClose.ForeColor = System.Drawing.Color.White;
            this.BtnClose.Location = new System.Drawing.Point(615, 10);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(75, 23);
            this.BtnClose.TabIndex = 0;
            this.BtnClose.Text = "Close";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // BtnConnect
            // 
            this.BtnConnect.AccessibleName = "BtnConnect";
            this.BtnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnConnect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnConnect.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnConnect.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnConnect.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnConnect.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnConnect.ForeColor = System.Drawing.Color.White;
            this.BtnConnect.Location = new System.Drawing.Point(12, 10);
            this.BtnConnect.Name = "BtnConnect";
            this.BtnConnect.Size = new System.Drawing.Size(75, 23);
            this.BtnConnect.TabIndex = 0;
            this.BtnConnect.Text = "Connect";
            this.ConnectToolTip.SetToolTip(this.BtnConnect, "Hold shift when clicking connect to input a manual IPv4 address\r\ninstead of using" +
        " the default Xbox 360 Neighborhood console.\r\n");
            this.BtnConnect.UseVisualStyleBackColor = false;
            this.BtnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            // 
            // BtnMinimize
            // 
            this.BtnMinimize.AccessibleName = "BtnMinimize";
            this.BtnMinimize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnMinimize.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMinimize.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnMinimize.ForeColor = System.Drawing.Color.White;
            this.BtnMinimize.Location = new System.Drawing.Point(534, 10);
            this.BtnMinimize.Name = "BtnMinimize";
            this.BtnMinimize.Size = new System.Drawing.Size(75, 23);
            this.BtnMinimize.TabIndex = 0;
            this.BtnMinimize.Text = "Minimize";
            this.BtnMinimize.UseVisualStyleBackColor = false;
            this.BtnMinimize.Click += new System.EventHandler(this.BtnMinimize_Click);
            // 
            // PanelHeader
            // 
            this.PanelHeader.AccessibleName = "PanelHeader";
            this.PanelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.PanelHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PanelHeader.Controls.Add(this.LabelConnectionStatus);
            this.PanelHeader.Controls.Add(this.LabelTitle);
            this.PanelHeader.Controls.Add(this.BtnClose);
            this.PanelHeader.Controls.Add(this.BtnConnect);
            this.PanelHeader.Controls.Add(this.BtnTheme);
            this.PanelHeader.Controls.Add(this.BtnMinimize);
            this.PanelHeader.Location = new System.Drawing.Point(10, 10);
            this.PanelHeader.Name = "PanelHeader";
            this.PanelHeader.Size = new System.Drawing.Size(701, 44);
            this.PanelHeader.TabIndex = 1;
            this.PanelHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            // 
            // LabelConnectionStatus
            // 
            this.LabelConnectionStatus.AccessibleName = "LabelConnectionStatus";
            this.LabelConnectionStatus.AutoSize = true;
            this.LabelConnectionStatus.BackColor = System.Drawing.Color.Transparent;
            this.LabelConnectionStatus.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LabelConnectionStatus.ForeColor = System.Drawing.Color.White;
            this.LabelConnectionStatus.Location = new System.Drawing.Point(95, 15);
            this.LabelConnectionStatus.Name = "LabelConnectionStatus";
            this.LabelConnectionStatus.Size = new System.Drawing.Size(115, 13);
            this.LabelConnectionStatus.TabIndex = 1;
            this.LabelConnectionStatus.Text = "Status: Disconnected";
            this.LabelConnectionStatus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            // 
            // LabelTitle
            // 
            this.LabelTitle.AccessibleName = "LabelTitle";
            this.LabelTitle.AutoSize = true;
            this.LabelTitle.BackColor = System.Drawing.Color.Transparent;
            this.LabelTitle.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelTitle.ForeColor = System.Drawing.Color.White;
            this.LabelTitle.Location = new System.Drawing.Point(298, 3);
            this.LabelTitle.Name = "LabelTitle";
            this.LabelTitle.Size = new System.Drawing.Size(102, 36);
            this.LabelTitle.TabIndex = 0;
            this.LabelTitle.Text = "SE EDIT";
            this.LabelTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            // 
            // BtnTheme
            // 
            this.BtnTheme.AccessibleName = "BtnTheme";
            this.BtnTheme.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnTheme.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnTheme.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnTheme.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnTheme.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnTheme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BtnTheme.ForeColor = System.Drawing.Color.White;
            this.BtnTheme.Location = new System.Drawing.Point(505, 10);
            this.BtnTheme.Name = "BtnTheme";
            this.BtnTheme.Size = new System.Drawing.Size(23, 23);
            this.BtnTheme.TabIndex = 0;
            this.BtnTheme.Text = "💡";
            this.BtnTheme.UseVisualStyleBackColor = false;
            this.BtnTheme.Click += new System.EventHandler(this.BtnTheme_Click);
            // 
            // PanelHeaderUnderline
            // 
            this.PanelHeaderUnderline.AccessibleName = "PanelHeaderUnderline";
            this.PanelHeaderUnderline.BackColor = System.Drawing.Color.Cyan;
            this.PanelHeaderUnderline.Location = new System.Drawing.Point(10, 53);
            this.PanelHeaderUnderline.Name = "PanelHeaderUnderline";
            this.PanelHeaderUnderline.Size = new System.Drawing.Size(701, 1);
            this.PanelHeaderUnderline.TabIndex = 2;
            this.PanelHeaderUnderline.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            // 
            // TextBoxCommand
            // 
            this.TextBoxCommand.AccessibleName = "TextBoxCommand";
            this.TextBoxCommand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.TextBoxCommand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TextBoxCommand.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.TextBoxCommand.ForeColor = System.Drawing.Color.White;
            this.TextBoxCommand.Location = new System.Drawing.Point(39, 65);
            this.TextBoxCommand.Name = "TextBoxCommand";
            this.TextBoxCommand.Size = new System.Drawing.Size(620, 23);
            this.TextBoxCommand.TabIndex = 3;
            this.TextBoxCommand.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // BtnSendCommand
            // 
            this.BtnSendCommand.AccessibleName = "BtnSendCommand";
            this.BtnSendCommand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnSendCommand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSendCommand.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnSendCommand.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnSendCommand.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnSendCommand.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnSendCommand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSendCommand.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnSendCommand.ForeColor = System.Drawing.Color.White;
            this.BtnSendCommand.Location = new System.Drawing.Point(226, 104);
            this.BtnSendCommand.Name = "BtnSendCommand";
            this.BtnSendCommand.Size = new System.Drawing.Size(120, 23);
            this.BtnSendCommand.TabIndex = 0;
            this.BtnSendCommand.Text = "Send Command";
            this.SendCommandTooltip.SetToolTip(this.BtnSendCommand, "Press ENTER while the command input\r\nis focused to send a command.");
            this.BtnSendCommand.UseVisualStyleBackColor = false;
            this.BtnSendCommand.Click += new System.EventHandler(this.BtnSendCommand_Click);
            // 
            // BtnRebootCold
            // 
            this.BtnRebootCold.AccessibleName = "BtnRebootCold";
            this.BtnRebootCold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnRebootCold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRebootCold.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnRebootCold.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnRebootCold.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnRebootCold.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnRebootCold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRebootCold.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnRebootCold.ForeColor = System.Drawing.Color.White;
            this.BtnRebootCold.Location = new System.Drawing.Point(257, 26);
            this.BtnRebootCold.Name = "BtnRebootCold";
            this.BtnRebootCold.Size = new System.Drawing.Size(89, 23);
            this.BtnRebootCold.TabIndex = 0;
            this.BtnRebootCold.Text = "Cold Reboot";
            this.BtnRebootCold.UseVisualStyleBackColor = false;
            this.BtnRebootCold.Click += new System.EventHandler(this.BtnRebootCold_Click);
            // 
            // BtnRebootWarm
            // 
            this.BtnRebootWarm.AccessibleName = "BtnRebootWarm";
            this.BtnRebootWarm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnRebootWarm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRebootWarm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnRebootWarm.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnRebootWarm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnRebootWarm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnRebootWarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRebootWarm.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnRebootWarm.ForeColor = System.Drawing.Color.White;
            this.BtnRebootWarm.Location = new System.Drawing.Point(352, 26);
            this.BtnRebootWarm.Name = "BtnRebootWarm";
            this.BtnRebootWarm.Size = new System.Drawing.Size(89, 23);
            this.BtnRebootWarm.TabIndex = 0;
            this.BtnRebootWarm.Text = "Warm Reboot";
            this.BtnRebootWarm.UseVisualStyleBackColor = false;
            this.BtnRebootWarm.Click += new System.EventHandler(this.BtnRebootWarm_Click);
            // 
            // BtnSendChat
            // 
            this.BtnSendChat.AccessibleName = "BtnSendChat";
            this.BtnSendChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnSendChat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSendChat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnSendChat.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnSendChat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnSendChat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnSendChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSendChat.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnSendChat.ForeColor = System.Drawing.Color.White;
            this.BtnSendChat.Location = new System.Drawing.Point(478, 104);
            this.BtnSendChat.Name = "BtnSendChat";
            this.BtnSendChat.Size = new System.Drawing.Size(120, 23);
            this.BtnSendChat.TabIndex = 0;
            this.BtnSendChat.Text = "Send Chat Message";
            this.BtnSendChat.UseVisualStyleBackColor = false;
            this.BtnSendChat.Click += new System.EventHandler(this.BtnSendChat_Click);
            // 
            // BtnEnableCheats
            // 
            this.BtnEnableCheats.AccessibleName = "BtnEnableCheats";
            this.BtnEnableCheats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnEnableCheats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEnableCheats.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnEnableCheats.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnEnableCheats.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnEnableCheats.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnEnableCheats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEnableCheats.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnEnableCheats.ForeColor = System.Drawing.Color.White;
            this.BtnEnableCheats.Location = new System.Drawing.Point(100, 104);
            this.BtnEnableCheats.Name = "BtnEnableCheats";
            this.BtnEnableCheats.Size = new System.Drawing.Size(120, 23);
            this.BtnEnableCheats.TabIndex = 0;
            this.BtnEnableCheats.Text = "Enable Cheats";
            this.BtnEnableCheats.UseVisualStyleBackColor = false;
            this.BtnEnableCheats.Click += new System.EventHandler(this.BtnEnableCheats_Click);
            // 
            // BtnShutdown
            // 
            this.BtnShutdown.AccessibleName = "BtnShutdown";
            this.BtnShutdown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnShutdown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnShutdown.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnShutdown.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnShutdown.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnShutdown.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnShutdown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnShutdown.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnShutdown.ForeColor = System.Drawing.Color.White;
            this.BtnShutdown.Location = new System.Drawing.Point(162, 26);
            this.BtnShutdown.Name = "BtnShutdown";
            this.BtnShutdown.Size = new System.Drawing.Size(89, 23);
            this.BtnShutdown.TabIndex = 0;
            this.BtnShutdown.Text = "Shutdown";
            this.BtnShutdown.UseVisualStyleBackColor = false;
            this.BtnShutdown.Click += new System.EventHandler(this.BtnShutdown_Click);
            // 
            // BtnSendXNotify
            // 
            this.BtnSendXNotify.AccessibleName = "BtnSendXNotify";
            this.BtnSendXNotify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnSendXNotify.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSendXNotify.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnSendXNotify.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnSendXNotify.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnSendXNotify.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnSendXNotify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSendXNotify.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnSendXNotify.ForeColor = System.Drawing.Color.White;
            this.BtnSendXNotify.Location = new System.Drawing.Point(447, 26);
            this.BtnSendXNotify.Name = "BtnSendXNotify";
            this.BtnSendXNotify.Size = new System.Drawing.Size(89, 23);
            this.BtnSendXNotify.TabIndex = 0;
            this.BtnSendXNotify.Text = "XNotify";
            this.BtnSendXNotify.UseVisualStyleBackColor = false;
            this.BtnSendXNotify.Click += new System.EventHandler(this.BtnSendXNotify_Click);
            // 
            // MainPanel
            // 
            this.MainPanel.AccessibleName = "MainPanel";
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.MainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MainPanel.Controls.Add(this.TextBoxCommand);
            this.MainPanel.Controls.Add(this.BtnShutdown);
            this.MainPanel.Controls.Add(this.BtnRebootCold);
            this.MainPanel.Controls.Add(this.BtnEnableCheats);
            this.MainPanel.Controls.Add(this.BtnSendChat);
            this.MainPanel.Controls.Add(this.BtnSendXNotify);
            this.MainPanel.Controls.Add(this.BtnRebootWarm);
            this.MainPanel.Controls.Add(this.BtnSendClipboard);
            this.MainPanel.Controls.Add(this.BtnSendCommand);
            this.MainPanel.Location = new System.Drawing.Point(10, 53);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(701, 154);
            this.MainPanel.TabIndex = 4;
            // 
            // BtnSendClipboard
            // 
            this.BtnSendClipboard.AccessibleName = "BtnSendClipboard";
            this.BtnSendClipboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.BtnSendClipboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSendClipboard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(66)))));
            this.BtnSendClipboard.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(46)))));
            this.BtnSendClipboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.BtnSendClipboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.BtnSendClipboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSendClipboard.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BtnSendClipboard.ForeColor = System.Drawing.Color.White;
            this.BtnSendClipboard.Location = new System.Drawing.Point(352, 104);
            this.BtnSendClipboard.Name = "BtnSendClipboard";
            this.BtnSendClipboard.Size = new System.Drawing.Size(120, 23);
            this.BtnSendClipboard.TabIndex = 0;
            this.BtnSendClipboard.Text = "Send Clipboard";
            this.BtnSendClipboard.UseVisualStyleBackColor = false;
            this.BtnSendClipboard.Click += new System.EventHandler(this.BtnSendClipboard_Click);
            // 
            // LabelVersion
            // 
            this.LabelVersion.AccessibleName = "LabelVersion";
            this.LabelVersion.AutoSize = true;
            this.LabelVersion.BackColor = System.Drawing.Color.Transparent;
            this.LabelVersion.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LabelVersion.ForeColor = System.Drawing.Color.White;
            this.LabelVersion.Location = new System.Drawing.Point(7, 210);
            this.LabelVersion.Name = "LabelVersion";
            this.LabelVersion.Size = new System.Drawing.Size(106, 13);
            this.LabelVersion.TabIndex = 1;
            this.LabelVersion.Text = "Version 1.0.1 Public";
            this.LabelVersion.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            // 
            // LabelAuthor
            // 
            this.LabelAuthor.AccessibleName = "LabelAuthor";
            this.LabelAuthor.AutoSize = true;
            this.LabelAuthor.BackColor = System.Drawing.Color.Transparent;
            this.LabelAuthor.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LabelAuthor.ForeColor = System.Drawing.Color.White;
            this.LabelAuthor.Location = new System.Drawing.Point(609, 210);
            this.LabelAuthor.Name = "LabelAuthor";
            this.LabelAuthor.Size = new System.Drawing.Size(106, 13);
            this.LabelAuthor.TabIndex = 1;
            this.LabelAuthor.Text = "Made by Papa Quill";
            this.LabelAuthor.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.LabelAuthor.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            // 
            // LabelGame
            // 
            this.LabelGame.AccessibleName = "LabelGame";
            this.LabelGame.BackColor = System.Drawing.Color.Transparent;
            this.LabelGame.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LabelGame.ForeColor = System.Drawing.Color.White;
            this.LabelGame.Location = new System.Drawing.Point(225, 210);
            this.LabelGame.Name = "LabelGame";
            this.LabelGame.Size = new System.Drawing.Size(270, 13);
            this.LabelGame.TabIndex = 1;
            this.LabelGame.Text = "Waiting...";
            this.LabelGame.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LabelGame.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            // 
            // ConnectToolTip
            // 
            this.ConnectToolTip.ToolTipTitle = "Manual Connection Hint:";
            // 
            // SendCommandTooltip
            // 
            this.SendCommandTooltip.ToolTipTitle = "Send Command Hint:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(722, 228);
            this.Controls.Add(this.LabelAuthor);
            this.Controls.Add(this.LabelGame);
            this.Controls.Add(this.LabelVersion);
            this.Controls.Add(this.PanelHeaderUnderline);
            this.Controls.Add(this.PanelHeader);
            this.Controls.Add(this.MainPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(722, 228);
            this.MinimumSize = new System.Drawing.Size(722, 228);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SE Edit v1.0.1";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MoveWindow);
            this.PanelHeader.ResumeLayout(false);
            this.PanelHeader.PerformLayout();
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Button BtnConnect;
        private System.Windows.Forms.Button BtnMinimize;
        private System.Windows.Forms.Panel PanelHeader;
        private System.Windows.Forms.Panel PanelHeaderUnderline;
        private System.Windows.Forms.Label LabelTitle;
        private System.Windows.Forms.Label LabelConnectionStatus;
        private System.Windows.Forms.TextBox TextBoxCommand;
        private System.Windows.Forms.Button BtnSendCommand;
        private System.Windows.Forms.Button BtnRebootCold;
        private System.Windows.Forms.Button BtnRebootWarm;
        private System.Windows.Forms.Button BtnSendChat;
        private System.Windows.Forms.Button BtnEnableCheats;
        private System.Windows.Forms.Button BtnShutdown;
        private System.Windows.Forms.Button BtnSendXNotify;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Label LabelVersion;
        private System.Windows.Forms.Label LabelAuthor;
        private System.Windows.Forms.Label LabelGame;
        private System.Windows.Forms.Button BtnTheme;
        private System.Windows.Forms.Button BtnSendClipboard;
        private System.Windows.Forms.ToolTip ConnectToolTip;
        private System.Windows.Forms.ToolTip SendCommandTooltip;
    }
}

