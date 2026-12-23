using System;
using System.Timers;

namespace DriveMirror
{
    public sealed class Scheduler : IDisposable
    {
        private readonly ScheduleManager _scheduleManager;
        private readonly System.Timers.Timer _timer;
        private readonly object _tickLock = new object();

        public event Action OnScheduledSync;

        public Scheduler(ScheduleManager scheduleManager)
        {
            _scheduleManager = scheduleManager;
            _timer = new System.Timers.Timer(60 * 1000);
            _timer.Elapsed += TimerElapsed;
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();
        public void Dispose() => _timer.Dispose();

        private void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            lock (_tickLock)
            {
                var settings = _scheduleManager.Settings;
                if (settings == null || !settings.IsEnabled)
                    return;

                var now = DateTime.Now;
                var days = settings.DaysOfWeek;
                if (days == null || days.Length != 7 || !days[(int)now.DayOfWeek])
                    return;

                if (Math.Abs((now.TimeOfDay - settings.ScheduledTime).TotalMinutes) > 1)
                    return;

                if (HasRunForThisSchedule(settings, now))
                    return;

                settings.LastRunDate = now.Date;
                _scheduleManager.Save();
                Logger.Log("[Scheduler] Triggering scheduled sync.");
                OnScheduledSync?.Invoke();
            }
        }

        private bool HasRunForThisSchedule(ScheduleSettings s, DateTime now)
        {
            var last = s.LastRunDate.Date;
            if (last == DateTime.MinValue.Date)
                return false;

            return s.RunFrequency switch
            {
                Frequency.Daily => last == now.Date,
                Frequency.Weekly => last == now.Date || (now.Date - last).TotalDays < 7,
                Frequency.Biweekly => last == now.Date || (now.Date - last).TotalDays < 14,
                Frequency.Monthly => last.Year == now.Year && last.Month == now.Month,
                _ => false
            };
        }
    }
}