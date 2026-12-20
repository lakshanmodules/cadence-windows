using System.Collections.Generic;

namespace Cadence.Core.Settings;

/// <summary>
/// Settings model with eight panes as data.
/// Matches macOS CadenceUI/Settings/SettingsModel.swift.
/// </summary>
public sealed class SettingsModel
{
    public List<SettingsPane> Panes { get; } = new()
    {
        new SettingsPane("general", "General", BuildGeneralPane()),
        new SettingsPane("reminders", "Reminders", BuildRemindersPane()),
        new SettingsPane("capture", "Capture", BuildCapturePane()),
        new SettingsPane("sources", "Sources", BuildSourcesPane()),
        new SettingsPane("tickets", "Tickets", BuildTicketsPane()),
        new SettingsPane("privacy", "Privacy", BuildPrivacyPane()),
        new SettingsPane("data", "Data", BuildDataPane()),
        new SettingsPane("about", "About", BuildAboutPane()),
    };

    public SettingsPane? GetPane(string id) => Panes.Find(p => p.Id == id);

    private static List<SettingsRow> BuildGeneralPane() => new()
    {
        new SettingsRow("discreet_mode", "Discreet mode", "Hide task titles and Tempo", "toggle"),
        new SettingsRow("increase_contrast", "Increase contrast", "Higher contrast colors", "toggle"),
        new SettingsRow("tempo_enabled", "Tempo", "Show rhythm animation", "toggle"),
        new SettingsRow("sound_cues", "Sound cues", "Play sounds for actions", "toggle"),
    };

    private static List<SettingsRow> BuildRemindersPane() => new()
    {
        new SettingsRow("notifications_enabled", "Notifications", "Show reminders and wrap-up", "toggle"),
        new SettingsRow("reminder_time", "Reminder time", "When to remind you", "time"),
        new SettingsRow("wrapup_time", "Wrap-up time", "When to suggest wrap-up", "time"),
        new SettingsRow("notification_actions", "Notification actions", "Show action buttons", "toggle"),
    };

    private static List<SettingsRow> BuildCapturePane() => new()
    {
        new SettingsRow("capture_hotkey", "Capture hotkey", "Global capture shortcut", "hotkey"),
        new SettingsRow("quick_note_hotkey", "Quick note hotkey", "Quick note shortcut", "hotkey"),
        new SettingsRow("discreet_mode_hotkey", "Discreet mode hotkey", "Toggle discreet mode", "hotkey"),
    };

    private static List<SettingsRow> BuildSourcesPane() => new()
    {
        // Populated dynamically from collectors
    };

    private static List<SettingsRow> BuildTicketsPane() => new()
    {
        new SettingsRow("ticket_patterns", "Ticket patterns", "How to recognize ticket IDs", "text"),
        new SettingsRow("ticket_auto_link", "Auto-link tickets", "Automatically link to tickets", "toggle"),
    };

    private static List<SettingsRow> BuildPrivacyPane() => new()
    {
        new SettingsRow("analytics_enabled", "Analytics", "Send anonymous usage data", "toggle"),
        new SettingsRow("crash_reports", "Crash reports", "Send crash reports", "toggle"),
    };

    private static List<SettingsRow> BuildDataPane() => new()
    {
        new SettingsRow("auto_backup", "Auto-backup", "Back up automatically", "toggle"),
        new SettingsRow("backup_retention", "Backup retention", "How many days to keep", "number"),
        new SettingsRow("export_data", "Export data", "Export all data as JSON", "button"),
        new SettingsRow("import_data", "Import data", "Import data from JSON", "button"),
    };

    private static List<SettingsRow> BuildAboutPane() => new()
    {
        new SettingsRow("version", "Version", "Current version", "label"),
        new SettingsRow("mechanism", "Network mechanism", "How collectors run", "label"),
        new SettingsRow("privacy_statement", "Privacy", "What leaves this machine", "label"),
    };
}

public sealed class SettingsPane
{
    public string Id { get; }
    public string Title { get; }
    public List<SettingsRow> Rows { get; }

    public SettingsPane(string id, string title, List<SettingsRow> rows)
    {
        Id = id;
        Title = title;
        Rows = rows;
    }
}

public sealed class SettingsRow
{
    public string Id { get; }
    public string Label { get; }
    public string Description { get; }
    public string Type { get; }

    public SettingsRow(string id, string label, string description, string type)
    {
        Id = id;
        Label = label;
        Description = description;
        Type = type;
    }
}