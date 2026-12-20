using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Cadence.Core.Config
{
    /// <summary>
    /// Application preferences model. Stores user settings in JSON format.
    /// </summary>
    public class AppPreferences
    {
        private static readonly string PrefFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence",
            "preferences.json"
        );

        private static AppPreferences? _instance;
        private static readonly object _lock = new object();

        public static AppPreferences Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = Load();
                        }
                    }
                }
                return _instance;
            }
        }

        // Backup settings
        public int DailyBackupRetention { get; set; } = 14;
        public int WeeklyBackupRetention { get; set; } = 8;
        public bool EnableAutoBackup { get; set; } = true;

        // UI settings
        public string Theme { get; set; } = "dark"; // dark, light, auto
        public bool ReduceMotion { get; set; } = false;
        public double UIScale { get; set; } = 1.0;

        // Notification settings
        public bool EnableNotifications { get; set; } = true;
        public string NotificationSound { get; set; } = "default";

        // Data settings
        public string DataLocation { get; set; } = "";
        public bool EnableEncryption { get; set; } = false;

        // Capture settings
        public string CaptureHotkey { get; set; } = "Ctrl+Shift+C";
        public bool CaptureOnStartup { get; set; } = true;

        // Privacy settings
        public bool EnableTelemetry { get; set; } = false;
        public bool EnableCrashReporting { get; set; } = false;

        /// <summary>
        /// Load preferences from disk.
        /// </summary>
        private static AppPreferences Load()
        {
            try
            {
                if (File.Exists(PrefFilePath))
                {
                    var json = File.ReadAllText(PrefFilePath);
                    return JsonSerializer.Deserialize<AppPreferences>(json) ?? new AppPreferences();
                }
            }
            catch
            {
                // If loading fails, return defaults
            }

            return new AppPreferences();
        }

        /// <summary>
        /// Save preferences to disk.
        /// </summary>
        public void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(PrefFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var json = JsonSerializer.Serialize(this, options);
                File.WriteAllText(PrefFilePath, json);
            }
            catch
            {
                // If saving fails, silently ignore
            }
        }

        /// <summary>
        /// Reset preferences to defaults.
        /// </summary>
        public void ResetToDefaults()
        {
            DailyBackupRetention = 14;
            WeeklyBackupRetention = 8;
            EnableAutoBackup = true;
            Theme = "dark";
            ReduceMotion = false;
            UIScale = 1.0;
            EnableNotifications = true;
            NotificationSound = "default";
            EnableEncryption = false;
            CaptureHotkey = "Ctrl+Shift+C";
            CaptureOnStartup = true;
            EnableTelemetry = false;
            EnableCrashReporting = false;
            Save();
        }
    }
}