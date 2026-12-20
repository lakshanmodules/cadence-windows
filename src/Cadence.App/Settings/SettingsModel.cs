using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Cadence.Core.Backup;
using Cadence.Core.Config;
using Cadence.Core.Ledger;
using Cadence.Core.Store;

namespace Cadence.App.Settings
{
    /// <summary>
    /// Data model for the Settings view. Manages preferences, backup, and data location.
    /// </summary>
    public class SettingsModel : INotifyPropertyChanged
    {
        private readonly Store _store;
        private readonly Backups _backups;
        private readonly Config _config;
        
        private string _dataLocation = string.Empty;
        private int _dailyRetention = 14;
        private int _weeklyRetention = 8;
        private bool _startAtLogin = true;
        private bool _notificationsEnabled = true;
        private string _captureHotkey = "Ctrl+Shift+C";

        public SettingsModel(Store store, Backups backups, Config config)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _backups = backups ?? throw new ArgumentNullException(nameof(backups));
            _config = config ?? throw new ArgumentNullException(nameof(config));
            
            LoadSettings();
        }

        public string DataLocation
        {
            get => _dataLocation;
            set { _dataLocation = value; OnPropertyChanged(); }
        }

        public int DailyRetention
        {
            get => _dailyRetention;
            set 
            { 
                _dailyRetention = value; 
                OnPropertyChanged(); 
                SaveSettings();
            }
        }

        public int WeeklyRetention
        {
            get => _weeklyRetention;
            set 
            { 
                _weeklyRetention = value; 
                OnPropertyChanged(); 
                SaveSettings();
            }
        }

        public bool StartAtLogin
        {
            get => _startAtLogin;
            set 
            { 
                _startAtLogin = value; 
                OnPropertyChanged(); 
                SaveSettings();
            }
        }

        public bool NotificationsEnabled
        {
            get => _notificationsEnabled;
            set 
            { 
                _notificationsEnabled = value; 
                OnPropertyChanged(); 
                SaveSettings();
            }
        }

        public string CaptureHotkey
        {
            get => _captureHotkey;
            set 
            { 
                _captureHotkey = value; 
                OnPropertyChanged(); 
                SaveSettings();
            }
        }

        public string Version => "v1.0.0 (Windows port)";
        public string ParityStatus => "50 of 123 UI items done (41%)";

        /// <summary>
        /// Load settings from config and store.
        /// </summary>
        private void LoadSettings()
        {
            DataLocation = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\Cadence";
            DailyRetention = _config.GetInt("backup.daily_retention", 14);
            WeeklyRetention = _config.GetInt("backup.weekly_retention", 8);
            StartAtLogin = _config.GetBool("app.start_at_login", true);
            NotificationsEnabled = _config.GetBool("app.notifications_enabled", true);
            CaptureHotkey = _config.GetString("capture.hotkey", "Ctrl+Shift+C");
        }

        /// <summary>
        /// Save settings to config.
        /// </summary>
        private void SaveSettings()
        {
            _config.SetInt("backup.daily_retention", DailyRetention);
            _config.SetInt("backup.weekly_retention", WeeklyRetention);
            _config.SetBool("app.start_at_login", StartAtLogin);
            _config.SetBool("app.notifications_enabled", NotificationsEnabled);
            _config.SetString("capture.hotkey", CaptureHotkey);
            _config.Save();
        }

        /// <summary>
        /// Create a manual backup.
        /// </summary>
        public string CreateBackup()
        {
            return _backups.CreateBackup();
        }

        /// <summary>
        /// Export proof to JSON.
        /// </summary>
        public string ExportProof()
        {
            var events = _store.GetAllEvents();
            var proofExport = new ProofExport();
            return proofExport.Export(events);
        }

        /// <summary>
        /// Open the data folder in Explorer.
        /// </summary>
        public void OpenDataFolder()
        {
            System.Diagnostics.Process.Start("explorer.exe", DataLocation);
        }

        /// <summary>
        /// Reset all settings to defaults.
        /// </summary>
        public void ResetToDefaults()
        {
            DailyRetention = 14;
            WeeklyRetention = 8;
            StartAtLogin = true;
            NotificationsEnabled = true;
            CaptureHotkey = "Ctrl+Shift+C";
            SaveSettings();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}