using System;
using System.IO;

namespace DriveMirror
{
    public static class Logger
    {
        private static readonly object _logLock = new object();
        private static readonly string LogPath = Path.Combine(AppContext.BaseDirectory, "DriveMirror.log");

        public static void Log(string message)
        {
            lock (_logLock)
            {
                try
                {
                    File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
                }
                catch
                {
                }
            }
        }
    }
}