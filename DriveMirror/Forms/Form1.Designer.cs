namespace DriveMirror
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            System.Windows.Forms.TabControl tabControl = new System.Windows.Forms.TabControl();
            tabControl.Dock = System.Windows.Forms.DockStyle.Fill;

            System.Windows.Forms.TabPage mainTab = new System.Windows.Forms.TabPage("ManualSync");

            comboSource = new System.Windows.Forms.ComboBox();
            comboDest = new System.Windows.Forms.ComboBox();
            btnSyncNow = new System.Windows.Forms.Button();
            btnRefreshDrives = new System.Windows.Forms.Button();
            txtLog = new System.Windows.Forms.TextBox();
            notifyIcon1 = new System.Windows.Forms.NotifyIcon(components);
            trayMenu = new System.Windows.Forms.ContextMenuStrip(components);
            mnuOpen = new System.Windows.Forms.ToolStripMenuItem();
            mnuEnabled = new System.Windows.Forms.ToolStripMenuItem();
            mnuStartWin = new System.Windows.Forms.ToolStripMenuItem();
            mnuStartMin = new System.Windows.Forms.ToolStripMenuItem();
            mnuCloseTray = new System.Windows.Forms.ToolStripMenuItem();
            mnuExit = new System.Windows.Forms.ToolStripMenuItem();

            this.SuspendLayout();

            comboSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboSource.FormattingEnabled = true;
            comboSource.Location = new System.Drawing.Point(16, 18);
            comboSource.Size = new System.Drawing.Size(160, 28);
            comboSource.TabIndex = 0;

            comboDest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboDest.FormattingEnabled = true;
            comboDest.Location = new System.Drawing.Point(200, 18);
            comboDest.Size = new System.Drawing.Size(160, 28);
            comboDest.TabIndex = 1;

            btnSyncNow.Location = new System.Drawing.Point(383, 18);
            btnSyncNow.Name = "btnSyncNow";
            btnSyncNow.Size = new System.Drawing.Size(100, 35);
            btnSyncNow.TabIndex = 2;
            btnSyncNow.Text = "Sync Now";
            btnSyncNow.UseVisualStyleBackColor = true;
            btnSyncNow.Click += btnSyncNow_Click;

            btnRefreshDrives.Location = new System.Drawing.Point(493, 18);
            btnRefreshDrives.Name = "btnRefreshDrives";
            btnRefreshDrives.Size = new System.Drawing.Size(120, 35);
            btnRefreshDrives.TabIndex = 3;
            btnRefreshDrives.Text = "Refresh";
            btnRefreshDrives.UseVisualStyleBackColor = true;
            btnRefreshDrives.Click += btnRefreshDrives_Click;

            txtLog.Location = new System.Drawing.Point(18, 63);
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtLog.Size = new System.Drawing.Size(595, 306);
            txtLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtLog.TabIndex = 4;

            mnuOpen.Text = "Open";
            mnuOpen.Click += mnuOpen_Click;

            mnuEnabled.Text = "Enable Scheduling";
            mnuEnabled.CheckOnClick = true;
            mnuEnabled.Click += mnuEnabled_Click;

            mnuStartWin.Text = "Start with Windows";
            mnuStartWin.CheckOnClick = true;
            mnuStartWin.Click += mnuStartWin_Click;

            mnuStartMin.Text = "Start Minimized";
            mnuStartMin.CheckOnClick = true;
            mnuStartMin.Click += mnuStartMin_Click;

            mnuCloseTray.Text = "Close to System Tray";
            mnuCloseTray.CheckOnClick = true;
            mnuCloseTray.Click += mnuCloseTray_Click;

            mnuExit.Text = "Exit";
            mnuExit.Click += mnuExit_Click;

            trayMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                mnuOpen,
                new System.Windows.Forms.ToolStripSeparator(),
                mnuEnabled,
                mnuStartWin,
                mnuStartMin,
                mnuCloseTray,
                new System.Windows.Forms.ToolStripSeparator(),
                mnuExit
            });

            notifyIcon1.Text = "Drive Mirror";
            notifyIcon1.Icon = System.Drawing.SystemIcons.Application;
            notifyIcon1.ContextMenuStrip = trayMenu;
            notifyIcon1.Visible = true;
            notifyIcon1.DoubleClick += notifyIcon1_DoubleClick;

            mainTab.Controls.Add(txtLog);
            mainTab.Controls.Add(btnRefreshDrives);
            mainTab.Controls.Add(btnSyncNow);
            mainTab.Controls.Add(comboDest);
            mainTab.Controls.Add(comboSource);
            tabControl.TabPages.Add(mainTab);

            System.Windows.Forms.TabPage schedulingTab = new System.Windows.Forms.TabPage("ScheduledSync");

            chkScheduleEnabled = new System.Windows.Forms.CheckBox();
            chkScheduleEnabled.Text = "Enable Scheduling";
            chkScheduleEnabled.Location = new System.Drawing.Point(16, 18);
            chkScheduleEnabled.AutoSize = true;
            schedulingTab.Controls.Add(chkScheduleEnabled);

            dayChecks = new System.Windows.Forms.CheckBox[7];
            string[] dayNames = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            for (int i = 0; i < 7; i++)
            {
                dayChecks[i] = new System.Windows.Forms.CheckBox();
                dayChecks[i].Text = dayNames[i];
                dayChecks[i].Location = new System.Drawing.Point(16 + i * 60, 50);
                dayChecks[i].AutoSize = true;
                schedulingTab.Controls.Add(dayChecks[i]);
            }

            System.Windows.Forms.Label lblTime = new System.Windows.Forms.Label();
            lblTime.Text = "Scheduled Time:";
            lblTime.Location = new System.Drawing.Point(16, 90);
            lblTime.AutoSize = true;
            schedulingTab.Controls.Add(lblTime);

            timePickerScheduledTime = new System.Windows.Forms.DateTimePicker();
            timePickerScheduledTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            timePickerScheduledTime.ShowUpDown = true;
            timePickerScheduledTime.Location = new System.Drawing.Point(130, 85);
            schedulingTab.Controls.Add(timePickerScheduledTime);

            System.Windows.Forms.Label lblFrequency = new System.Windows.Forms.Label();
            lblFrequency.Text = "Frequency:";
            lblFrequency.Location = new System.Drawing.Point(16, 130);
            lblFrequency.AutoSize = true;
            schedulingTab.Controls.Add(lblFrequency);

            cmbFrequency = new System.Windows.Forms.ComboBox();
            cmbFrequency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFrequency.Location = new System.Drawing.Point(130, 125);
            cmbFrequency.Size = new System.Drawing.Size(120, 28);
            cmbFrequency.Items.AddRange(new object[] { "Daily", "Weekly", "Biweekly", "Monthly" });
            cmbFrequency.SelectedIndex = 1;
            schedulingTab.Controls.Add(cmbFrequency);

            System.Windows.Forms.Label lblScheduledSource = new System.Windows.Forms.Label();
            lblScheduledSource.Text = "Source Drive:";
            lblScheduledSource.Location = new System.Drawing.Point(16, 170);
            lblScheduledSource.AutoSize = true;
            schedulingTab.Controls.Add(lblScheduledSource);

            comboScheduledSource = new System.Windows.Forms.ComboBox();
            comboScheduledSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboScheduledSource.Location = new System.Drawing.Point(110, 165);
            comboScheduledSource.Size = new System.Drawing.Size(100, 28);
            schedulingTab.Controls.Add(comboScheduledSource);

            System.Windows.Forms.Label lblScheduledDest = new System.Windows.Forms.Label();
            lblScheduledDest.Text = "Destination Drive:";
            lblScheduledDest.Location = new System.Drawing.Point(230, 170);
            lblScheduledDest.AutoSize = true;
            schedulingTab.Controls.Add(lblScheduledDest);

            comboScheduledDest = new System.Windows.Forms.ComboBox();
            comboScheduledDest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboScheduledDest.Location = new System.Drawing.Point(350, 165);
            comboScheduledDest.Size = new System.Drawing.Size(100, 28);
            schedulingTab.Controls.Add(comboScheduledDest);

            chkStartWithWindows = new System.Windows.Forms.CheckBox();
            chkStartWithWindows.Text = "Start with Windows";
            chkStartWithWindows.Location = new System.Drawing.Point(16, 205);
            chkStartWithWindows.AutoSize = true;
            chkStartWithWindows.CheckedChanged += chkStartWithWindows_CheckedChanged;
            schedulingTab.Controls.Add(chkStartWithWindows);

            chkStartMin = new System.Windows.Forms.CheckBox();
            chkStartMin.Text = "Start minimized";
            chkStartMin.Location = new System.Drawing.Point(175, 205);
            chkStartMin.AutoSize = true;
            chkStartMin.CheckedChanged += chkStartMin_CheckedChanged;
            schedulingTab.Controls.Add(chkStartMin);

            chkCloseTray = new System.Windows.Forms.CheckBox();
            chkCloseTray.Text = "Close to system tray";
            chkCloseTray.Location = new System.Drawing.Point(310, 205);
            chkCloseTray.AutoSize = true;
            chkCloseTray.CheckedChanged += chkCloseTray_CheckedChanged;
            schedulingTab.Controls.Add(chkCloseTray);

            btnSaveSchedule = new System.Windows.Forms.Button();
            btnSaveSchedule.Text = "Save Settings";
            btnSaveSchedule.Location = new System.Drawing.Point(16, 240);
            btnSaveSchedule.AutoSize = true;
            btnSaveSchedule.Click += btnSaveSchedule_Click;
            schedulingTab.Controls.Add(btnSaveSchedule);

            tabControl.TabPages.Add(schedulingTab);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 403);
            this.Name = "Form1";
            this.Text = "Drive Mirror";
            this.Resize += Form1_Resize;
            this.Controls.Add(tabControl);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox comboSource;
        private System.Windows.Forms.ComboBox comboDest;
        private System.Windows.Forms.Button btnSyncNow;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ContextMenuStrip trayMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuEnabled;
        private System.Windows.Forms.ToolStripMenuItem mnuStartWin;
        private System.Windows.Forms.ToolStripMenuItem mnuStartMin;
        private System.Windows.Forms.ToolStripMenuItem mnuCloseTray;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.Button btnRefreshDrives;
        private System.Windows.Forms.CheckBox chkScheduleEnabled;
        private System.Windows.Forms.DateTimePicker timePickerScheduledTime;
        private System.Windows.Forms.ComboBox cmbFrequency;
        private System.Windows.Forms.CheckBox[] dayChecks;
        private System.Windows.Forms.CheckBox chkStartWithWindows;
        private System.Windows.Forms.CheckBox chkStartMin;
        private System.Windows.Forms.CheckBox chkCloseTray;
        private System.Windows.Forms.Button btnSaveSchedule;
        private System.Windows.Forms.ComboBox comboScheduledSource;
        private System.Windows.Forms.ComboBox comboScheduledDest;
    }
}