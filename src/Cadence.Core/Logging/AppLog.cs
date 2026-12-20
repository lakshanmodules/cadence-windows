using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Cadence.Core.Logging
{
    /// <summary>
    /// Application logging: structured log entries for debugging and diagnostics.
    /// </summary>
    public class AppLog
    {
        private static readonly string LogFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence",
            "logs",
            "cadence.log"
        );

        private static readonly object _lock = new();
        private static AppLog? _instance;

        public static AppLog Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new AppLog();
                        }
                    }
                }
                return _instance;
            }
        }

        public void Info(string message)
        {
            Write(LogSeverity.Info, message);
        }

        public void Warning(string message)
        {
            Write(LogSeverity.Warning, message);
        }

        public void Error(string message, Exception? ex = null)
        {
            var fullMessage = ex != null ? $"{message}: {ex.Message}" : message;
            Write(LogSeverity.Error, fullMessage);
        }

        public void Debug(string message)
        {
#if DEBUG
            Write(LogSeverity.Debug, message);
#endif
        }

        private void Write(LogSeverity severity, string message)
        {
            try
            {
                var entry = new LogEntry
                {
                    Timestamp = DateTimeOffset.UtcNow,
                    Severity = severity,
                    Message = message
                };

                var directory = Path.GetDirectoryName(LogFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(entry);
                
                lock (_lock)
                {
                    File.AppendAllText(LogFilePath, json + Environment.NewLine);
                }
            }
            catch
            {
                // If logging fails, silently ignore
            }
        }

        public List<LogEntry> GetRecentEntries(int count = 100)
        {
            var entries = new List<LogEntry>();

            try
            {
                if (File.Exists(LogFilePath))
                {
                    var lines = File.ReadAllLines(LogFilePath);
                    var recent = lines.Skip(Math.Max(0, lines.Length - count));

                    foreach (var line in recent)
                    {
                        try
                        {
                            var entry = JsonSerializer.Deserialize<LogEntry>(line);
                            if (entry != null)
                                entries.Add(entry);
                        }
                        catch
                        {
                            // Skip malformed lines
                        }
                    }
                }
            }
            catch
            {
                // If reading fails, return empty list
            }

            return entries;
        }

        public void Clear()
        {
            try
            {
                if (File.Exists(LogFilePath))
                {
                    File.Delete(LogFilePath);
                }
            }
            catch
            {
                // If clearing fails, silently ignore
            }
        }
    }

    public class LogEntry
    {
        public DateTimeOffset Timestamp { get; set; }
        public LogSeverity Severity { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public enum LogSeverity
    {
        Debug,
        Info,
        Warning,
        Error
    }
}