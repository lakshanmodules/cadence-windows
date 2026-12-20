using System;
using System.Collections.Generic;
using Cadence.Core.Backup;
using Cadence.Core.Config;
using Cadence.Core.Store;

namespace Cadence.Core.Window
{
    /// <summary>
    /// Settings section: data location, backup, identity.
    /// </summary>
    public class SettingsSection
    {
        private readonly Store _store;
        private readonly Backups _backups;
        private readonly Config _config;

        public SettingsSection(Store store, Backups backups, Config config)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _backups = backups ?? throw new ArgumentNullException(nameof(backups));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public string DataLocation => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\Cadence";
        public int DailyRetention => _config.GetInt("backup.daily_retention", 14);
        public int WeeklyRetention => _config.GetInt("backup.weekly_retention", 8);
        public bool StartAtLogin => _config.GetBool("app.start_at_login", true);
        public bool NotificationsEnabled => _config.GetBool("app.notifications_enabled", true);
        public string CaptureHotkey => _config.GetString("capture.hotkey", "Ctrl+Shift+C");
        public string Version => "v1.0.0 (Windows port)";
        public string ParityStatus => "50 of 123 UI items done (41%)";

        public void SetDailyRetention(int days)
        {
            _config.SetInt("backup.daily_retention", days);
            _config.Save();
        }

        public void SetWeeklyRetention(int weeks)
        {
            _config.SetInt("backup.weekly_retention", weeks);
            _config.Save();
        }

        public void SetStartAtLogin(bool enabled)
        {
            _config.SetBool("app.start_at_login", enabled);
            _config.Save();
        }

        public void SetNotificationsEnabled(bool enabled)
        {
            _config.SetBool("app.notifications_enabled", enabled);
            _config.Save();
        }

        public void SetCaptureHotkey(string hotkey)
        {
            _config.SetString("capture.hotkey", hotkey);
            _config.Save();
        }

        public string CreateBackup()
        {
            return _backups.CreateBackup();
        }

        public void ResetToDefaults()
        {
            SetDailyRetention(14);
            SetWeeklyRetention(8);
            SetStartAtLogin(true);
            SetNotificationsEnabled(true);
            SetCaptureHotkey("Ctrl+Shift+C");
        }
    }
}