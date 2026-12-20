using System;
using System.IO;
using Cadence.Core.Config;

namespace Cadence.Core.Store
{
    /// <summary>
    /// Store location: determines where the Cadence data is stored.
    /// </summary>
    public class StoreLocation
    {
        private readonly Config _config;

        public StoreLocation(Config config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public string DataDirectory
        {
            get
            {
                var customPath = _config.GetString("app.data_directory", "");
                if (!string.IsNullOrEmpty(customPath))
                    return customPath;

                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Cadence"
                );
            }
        }

        public string DatabasePath => Path.Combine(DataDirectory, "cadence.db");
        public string BackupDirectory => Path.Combine(DataDirectory, "backups");
        public string LogDirectory => Path.Combine(DataDirectory, "logs");
        public string ConfigPath => Path.Combine(DataDirectory, "config.json");
        public string PreferencesPath => Path.Combine(DataDirectory, "preferences.json");

        public void EnsureDirectoriesExist()
        {
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            if (!Directory.Exists(BackupDirectory))
                Directory.CreateDirectory(BackupDirectory);

            if (!Directory.Exists(LogDirectory))
                Directory.CreateDirectory(LogDirectory);
        }

        public bool IsDataDirectoryValid()
        {
            try
            {
                EnsureDirectoriesExist();
                return Directory.Exists(DataDirectory);
            }
            catch
            {
                return false;
            }
        }

        public void SetCustomDataDirectory(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path cannot be empty", nameof(path));

            if (!Directory.Exists(path))
                throw new DirectoryNotFoundException($"Directory does not exist: {path}");

            _config.SetString("app.data_directory", path);
            _config.Save();
        }

        public void ResetToDefault()
        {
            _config.SetString("app.data_directory", "");
            _config.Save();
        }
    }
}