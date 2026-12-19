using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Button = System.Windows.Controls.Button;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Settings view — profile, reminders, tickets, collectors, sounds, hotkey, backups, about.
/// Matches macOS CadenceUI/Settings/SettingsView.swift.
/// </summary>
public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        ShowPane("profile");
    }

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            ShowPane(tag);
            UpdateNavButtons(tag);
        }
    }

    private void ShowPane(string tag)
    {
        PaneProfile.Visibility = tag == "profile" ? Visibility.Visible : Visibility.Collapsed;
        PaneReminders.Visibility = tag == "reminders" ? Visibility.Visible : Visibility.Collapsed;
        PaneBackups.Visibility = tag == "backups" ? Visibility.Visible : Visibility.Collapsed;
        PaneAbout.Visibility = tag == "about" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateNavButtons(string activeTag)
    {
        SetNavButton(NavProfile, activeTag == "profile");
        SetNavButton(NavReminders, activeTag == "reminders");
        SetNavButton(NavTickets, activeTag == "tickets");
        SetNavButton(NavCollectors, activeTag == "collectors");
        SetNavButton(NavSounds, activeTag == "sounds");
        SetNavButton(NavHotkey, activeTag == "hotkey");
        SetNavButton(NavBackups, activeTag == "backups");
        SetNavButton(NavAbout, activeTag == "about");
    }

    private static void SetNavButton(Button btn, bool active)
    {
        btn.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
        btn.Foreground = active
            ? (System.Windows.Media.SolidColorBrush)System.Windows.Application.Current.FindResource("AccentColor")
            : (System.Windows.Media.SolidColorBrush)System.Windows.Application.Current.FindResource("TextSecondary");
    }

    private void BackupNow_Click(object sender, RoutedEventArgs e)
    {
        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence");
        var dbPath = Path.Combine(dataDir, "cadence.db");
        var backupDir = Path.Combine(dataDir, "backups");
        Directory.CreateDirectory(backupDir);

        using var store = new Cadence.Core.Store.Store(dbPath);
        var backups = new Cadence.Core.Backup.Backups(dbPath, backupDir, "UTC");
        var result = backups.Run(force: true);

        if (result.Created && result.File != null)
        {
            System.Windows.Forms.MessageBox.Show($"Backup created: {result.File.Path}", "Backups",
                System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
        }
        else
        {
            System.Windows.Forms.MessageBox.Show("Backup already up to date for today.", "Backups",
                System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
        }
    }

    private void ShowFolder_Click(object sender, RoutedEventArgs e)
    {
        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence");
        var backupDir = Path.Combine(dataDir, "backups");
        Directory.CreateDirectory(backupDir);
        System.Diagnostics.Process.Start("explorer.exe", backupDir);
    }

    private void RestoreBackup_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Forms.MessageBox.Show("Restore from backup — placeholder.", "Backups",
            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
    }
}
