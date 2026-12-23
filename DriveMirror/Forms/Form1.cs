using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DriveMirror
{
    public partial class Form1 : Form
    {
        readonly ScheduleManager mgr;
        readonly Scheduler sched;
        readonly object syncLock = new object();
        bool running = false;
        bool exiting = false;

        public Form1()
        {
            InitializeComponent();
            mgr = new ScheduleManager();
            LoadDrives();
            LoadUi();
            sched = new Scheduler(mgr);
            sched.OnScheduledSync += Sched_OnScheduledSync;
            sched.Start();
            if (mgr.Settings.StartMinimized)
            {
                WindowState = FormWindowState.Minimized;
                ShowInTaskbar = false;
            }
        }

        void LoadDrives()
        {
            var drives = DriveInfo.GetDrives().Select(d => d.Name).ToArray();
            comboSource.Items.Clear();
            comboDest.Items.Clear();
            comboScheduledSource.Items.Clear();
            comboScheduledDest.Items.Clear();

            comboSource.Items.AddRange(drives);
            comboDest.Items.AddRange(drives);
            comboScheduledSource.Items.AddRange(drives);
            comboScheduledDest.Items.AddRange(drives);

            if (!string.IsNullOrWhiteSpace(mgr.Settings.SourceDrive) && !comboScheduledSource.Items.Contains(mgr.Settings.SourceDrive))
                comboScheduledSource.Items.Add(mgr.Settings.SourceDrive);
            if (!string.IsNullOrWhiteSpace(mgr.Settings.DestDrive) && !comboScheduledDest.Items.Contains(mgr.Settings.DestDrive))
                comboScheduledDest.Items.Add(mgr.Settings.DestDrive);
        }

        void LoadUi()
        {
            var s = mgr.Settings;
            chkScheduleEnabled.Checked = s.IsEnabled;
            for (int i = 0; i < 7; i++)
                dayChecks[i].Checked = s.DaysOfWeek != null && i < s.DaysOfWeek.Length && s.DaysOfWeek[i];
            timePickerScheduledTime.Value = DateTime.Today.Add(s.ScheduledTime);
            cmbFrequency.SelectedItem = s.RunFrequency.ToString();
            if (!string.IsNullOrWhiteSpace(s.SourceDrive))
                comboScheduledSource.SelectedItem = s.SourceDrive;
            if (!string.IsNullOrWhiteSpace(s.DestDrive))
                comboScheduledDest.SelectedItem = s.DestDrive;
            if (!string.IsNullOrWhiteSpace(s.SourceDrive) && comboSource.Items.Contains(s.SourceDrive))
                comboSource.SelectedItem = s.SourceDrive;
            if (!string.IsNullOrWhiteSpace(s.DestDrive) && comboDest.Items.Contains(s.DestDrive))
                comboDest.SelectedItem = s.DestDrive;

            chkStartWithWindows.Checked = s.StartWithWindows;
            chkStartMin.Checked = s.StartMinimized;
            chkCloseTray.Checked = s.CloseToTray;
            SyncTray();
        }

        void PullUi()
        {
            var s = mgr.Settings;
            s.IsEnabled = chkScheduleEnabled.Checked;
            if (s.DaysOfWeek == null || s.DaysOfWeek.Length != 7)
                s.DaysOfWeek = new bool[7];
            for (int i = 0; i < 7; i++)
                s.DaysOfWeek[i] = dayChecks[i].Checked;
            s.ScheduledTime = timePickerScheduledTime.Value.TimeOfDay;
            if (Enum.TryParse<Frequency>(cmbFrequency.SelectedItem?.ToString(), out var f))
                s.RunFrequency = f;
            s.SourceDrive = comboScheduledSource.SelectedItem?.ToString() ?? "";
            s.DestDrive = comboScheduledDest.SelectedItem?.ToString() ?? "";
            s.StartWithWindows = chkStartWithWindows.Checked;
            s.StartMinimized = chkStartMin.Checked;
            s.CloseToTray = chkCloseTray.Checked;
        }

        void SyncTray()
        {
            var s = mgr.Settings;
            mnuEnabled.Checked = s.IsEnabled;
            mnuStartWin.Checked = s.StartWithWindows;
            mnuStartMin.Checked = s.StartMinimized;
            mnuCloseTray.Checked = s.CloseToTray;
        }

        void ApplyStartup(bool on)
        {
            var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
            if (on)
                k.SetValue("DriveMirror", $"\"{Application.ExecutablePath}\"");
            else
                k.DeleteValue("DriveMirror", false);
        }

        bool ConfirmMirror(string src, string dst)
        {
            var msg = $"Are you sure?\n\nThis will make \"{dst}\" an exact copy of \"{src}\" and permanently delete extra items on \"{dst}\" that are not on \"{src}\".";
            return MessageBox.Show(this, msg, "Confirm Mirror", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        string CleanPath(string p)
        {
            var full = Path.GetFullPath(p.Trim());
            if (full.Length > 3)
                full = full.TrimEnd('\\', '/');
            return full;
        }

        async Task RunMirrorAsync(string rawSrc, string rawDst, bool scheduled)
        {
            lock (syncLock)
            {
                if (running)
                {
                    WriteLine("Sync already running.");
                    return;
                }
                running = true;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(rawSrc) || string.IsNullOrWhiteSpace(rawDst))
                {
                    WriteLine("Source or destination is empty.");
                    return;
                }

                var src = CleanPath(rawSrc);
                var dst = CleanPath(rawDst);
                if (string.Equals(src, dst, StringComparison.OrdinalIgnoreCase))
                {
                    WriteLine("Source and destination cannot be the same.");
                    return;
                }

                var args = $"\"{src}\" \"{dst}\" /MIR /XO /Z /B /R:1 /W:30 /XD \"$RECYCLE.BIN\" \"System Volume Information\"";
                WriteLine($"Starting {(scheduled ? "scheduled" : "manual")} sync: {src} -> {dst}");

                await Task.Run(() =>
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "robocopy.exe",
                        Arguments = args,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    using var proc = new Process { StartInfo = psi };
                    proc.OutputDataReceived += (_, e) => { if (e.Data != null) WriteLine(e.Data); };
                    proc.ErrorDataReceived += (_, e) => { if (e.Data != null) WriteLine("ERR: " + e.Data); };
                    proc.Start();
                    proc.BeginOutputReadLine();
                    proc.BeginErrorReadLine();
                    proc.WaitForExit();
                    WriteLine($"Robocopy exited with code {proc.ExitCode}.");
                });
            }
            finally
            {
                lock (syncLock)
                {
                    running = false;
                }
            }
        }

        void Sched_OnScheduledSync()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(Sched_OnScheduledSync));
                return;
            }
            _ = RunMirrorAsync(mgr.Settings.SourceDrive, mgr.Settings.DestDrive, true);
        }

        void WriteLine(string text)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(WriteLine), text);
                return;
            }
            Logger.Log(text);
            if (!txtLog.IsDisposed)
                txtLog.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {text}{Environment.NewLine}");
        }

        void ToTray()
        {
            notifyIcon1.Visible = true;
            ShowInTaskbar = false;
            Hide();
        }

        void FromTray()
        {
            ShowInTaskbar = true;
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        void QuitApp()
        {
            exiting = true;
            sched.Stop();
            sched.Dispose();
            notifyIcon1.Visible = false;
            notifyIcon1.Dispose();
            Application.Exit();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (mgr.Settings.StartMinimized)
                ToTray();
        }

        void Form1_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
                ToTray();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!exiting && mgr.Settings.CloseToTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                ToTray();
                return;
            }
            if (!exiting)
            {
                exiting = true;
                sched.Stop();
                sched.Dispose();
                notifyIcon1.Visible = false;
                notifyIcon1.Dispose();
            }
            base.OnFormClosing(e);
        }

        async void btnSyncNow_Click(object sender, EventArgs e)
        {
            var src = comboSource.SelectedItem?.ToString() ?? "";
            var dst = comboDest.SelectedItem?.ToString() ?? "";
            if (!ConfirmMirror(src, dst)) return;
            await RunMirrorAsync(src, dst, false);
        }

        void btnRefreshDrives_Click(object sender, EventArgs e)
        {
            LoadDrives();
        }

        void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            PullUi();
            if (mgr.Settings.IsEnabled && !ConfirmMirror(mgr.Settings.SourceDrive, mgr.Settings.DestDrive))
            {
                mgr.Settings.IsEnabled = false;
                chkScheduleEnabled.Checked = false;
            }
            mgr.Save();
            ApplyStartup(mgr.Settings.StartWithWindows);
            SyncTray();
            WriteLine("Saved settings.");
        }

        void chkStartWithWindows_CheckedChanged(object sender, EventArgs e)
        {
            mgr.Settings.StartWithWindows = chkStartWithWindows.Checked;
            ApplyStartup(mgr.Settings.StartWithWindows);
            mgr.Save();
            SyncTray();
        }

        void chkStartMin_CheckedChanged(object sender, EventArgs e)
        {
            mgr.Settings.StartMinimized = chkStartMin.Checked;
            mgr.Save();
            SyncTray();
        }

        void chkCloseTray_CheckedChanged(object sender, EventArgs e)
        {
            mgr.Settings.CloseToTray = chkCloseTray.Checked;
            mgr.Save();
            SyncTray();
        }

        void mnuOpen_Click(object sender, EventArgs e)
        {
            FromTray();
        }

        void mnuEnabled_Click(object sender, EventArgs e)
        {
            chkScheduleEnabled.Checked = mnuEnabled.Checked;
            btnSaveSchedule_Click(sender, e);
        }

        void mnuStartWin_Click(object sender, EventArgs e)
        {
            chkStartWithWindows.Checked = mnuStartWin.Checked;
        }

        void mnuStartMin_Click(object sender, EventArgs e)
        {
            chkStartMin.Checked = mnuStartMin.Checked;
        }

        void mnuCloseTray_Click(object sender, EventArgs e)
        {
            chkCloseTray.Checked = mnuCloseTray.Checked;
        }

        void mnuExit_Click(object sender, EventArgs e)
        {
            QuitApp();
        }

        void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            FromTray();
        }
    }
}