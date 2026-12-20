using System;
using System.IO;
using System.Text.Json;

namespace Cadence.Core.Settings;

/// <summary>
/// Application preferences persisted as JSON.
/// Matches macOS CadenceUI/Settings/AppPreferences.swift.
/// </summary>
public sealed class AppPreferences
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string DiscreetMode { get; set; } = "off";
    public string IncreaseContrast { get; set; } = "off";
    public string TempoEnabled { get; set; } = "on";
    public string NotificationsEnabled { get; set; } = "on";
    public string ReminderTime { get; set; } = "17:30";
    public string WrapUpTime { get; set; } = "18:00";
    public string CaptureHotkey { get; set; } = "ctrl+alt+l";
    public string QuickNoteHotkey { get; set; } = "ctrl+alt+n";
    public string DiscreetModeHotkey { get; set; } = "ctrl+alt+d";
    public string SoundCuesEnabled { get; set; } = "on";
    public string NotificationActionsEnabled { get; set; } = "on";
    public string BackupRetention { get; set; } = "14";
    public string AutoBackupEnabled { get; set; } = "on";

    public static AppPreferences Load()
    {
        var path = GetPreferencesPath();
        if (!File.Exists(path))
            return new AppPreferences();

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<AppPreferences>(json, JsonOptions) ?? new AppPreferences();
        }
        catch
        {
            return new AppPreferences();
        }
    }

    public void Save()
    {
        var path = GetPreferencesPath();
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(this, JsonOptions);
        File.WriteAllText(path, json);
    }

    private static string GetPreferencesPath()
    {
        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence");
        return Path.Combine(dataDir, "preferences.json");
    }
}