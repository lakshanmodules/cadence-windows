using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace Cadence.App.Settings
{
    /// <summary>
    /// Actions for the Settings view: open folders, create backups, export proof, reset.
    /// </summary>
    public class SettingsActions
    {
        private readonly SettingsModel _model;

        public SettingsActions(SettingsModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
        }

        /// <summary>
        /// Open the data folder in Explorer.
        /// </summary>
        public void OpenDataFolder()
        {
            try
            {
                var path = _model.DataLocation;
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                Process.Start("explorer.exe", path);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open data folder: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Create a manual backup.
        /// </summary>
        public void CreateBackup()
        {
            try
            {
                var path = _model.CreateBackup();
                MessageBox.Show($"Backup created successfully:\n{path}", "Backup", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create backup: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Export proof to JSON file.
        /// </summary>
        public void ExportProof()
        {
            try
            {
                var json = _model.ExportProof();
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                    DefaultExt = ".json",
                    FileName = "proof.json"
                };

                if (dialog.ShowDialog() == true)
                {
                    File.WriteAllText(dialog.FileName, json);
                    MessageBox.Show($"Proof exported to:\n{dialog.FileName}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export proof: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Reset all settings to defaults.
        /// </summary>
        public void ResetToDefaults()
        {
            var result = MessageBox.Show(
                "This will reset all settings to their default values. Are you sure?",
                "Reset Settings",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _model.ResetToDefaults();
                MessageBox.Show("Settings have been reset to defaults.", "Reset", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Change the capture hotkey.
        /// </summary>
        public void ChangeHotkey()
        {
            // Simplified: would show a hotkey input dialog
            MessageBox.Show(
                "Hotkey customization is not yet implemented.\n\nCurrent hotkey: " + _model.CaptureHotkey,
                "Change Hotkey",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        /// <summary>
        /// Open the retention settings dialog.
        /// </summary>
        public void ConfigureRetention()
        {
            // Simplified: would show a retention input dialog
            MessageBox.Show(
                $"Retention settings:\n\nDaily backups: {_model.DailyRetention} days\nWeekly backups: {_model.WeeklyRetention} weeks\n\nRetention customization is not yet implemented.",
                "Retention",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}