using System.IO;
using System.Text.Json;

namespace DriveMirror
{
    public class ScheduleManager
    {
        private readonly string _filePath;
        private readonly object _ioLock = new object();

        public ScheduleSettings Settings { get; private set; }

        public ScheduleManager()
        {
            _filePath = Path.Combine(AppContext.BaseDirectory, "DriveMirrorData", "schedule.json");
            Load();
        }

        public void Save()
        {
            lock (_ioLock)
            {
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                var json = JsonSerializer.Serialize(Settings ?? new ScheduleSettings(), new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
        }

        public void Load()
        {
            lock (_ioLock)
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    Settings = JsonSerializer.Deserialize<ScheduleSettings>(json) ?? new ScheduleSettings();
                }
                else
                {
                    Settings = new ScheduleSettings();
                }

                if (Settings.DaysOfWeek == null || Settings.DaysOfWeek.Length != 7)
                    Settings.DaysOfWeek = new bool[7];
            }
        }
    }
}