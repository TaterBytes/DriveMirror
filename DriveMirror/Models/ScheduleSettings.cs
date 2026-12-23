using System;

namespace DriveMirror
{
    public enum Frequency
    {
        Daily,
        Weekly,
        Biweekly,
        Monthly
    }

    public class ScheduleSettings
    {
        public bool IsEnabled {get; set;} = false;
        public Frequency RunFrequency {get; set;} = Frequency.Weekly;
        public bool[] DaysOfWeek {get; set;} = new bool[7];
        public TimeSpan ScheduledTime {get; set;} = new TimeSpan(2, 0, 0);
        public string SourceDrive {get; set;} = "";
        public string DestDrive {get; set;} = "";
        public DateTime LastRunDate {get; set;} = DateTime.MinValue;
        public bool StartWithWindows {get; set;} = false;
        public bool StartMinimized {get; set;} = false;
        public bool CloseToTray {get; set;} = false;
    }
}