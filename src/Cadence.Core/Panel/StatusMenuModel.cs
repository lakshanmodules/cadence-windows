using System;
using System.Collections.Generic;
using Cadence.Core.Day;

namespace Cadence.Core.Panel;

/// <summary>
/// The status menu's seven entries, their enablement and the day-off submenu.
/// Matches macOS Cadence Panel.StatusMenuModel.
/// </summary>
public sealed class StatusMenuModel
{
    public sealed record MenuItem(string Id, string Label, bool Enabled, string? Submenu = null);

    public List<MenuItem> Items { get; } = new();

    public StatusMenuModel(DayStory.DayState? state, bool isPaused)
    {
        var off = PanelContent.IsOff(state);
        var sealedDay = state == DayStory.DayState.Sealed || state == DayStory.DayState.EditedAfterWrapUp;
        var problem = state == DayStory.DayState.StoreProblem;

        Items.Add(new MenuItem("open", "Open Cadence", true));
        Items.Add(new MenuItem("insights", "Insights", true));
        Items.Add(new MenuItem("recap", "Recap", true));

        // Day-off submenu (hidden on days off, sealed days, and errors)
        var showDayOff = state != null && !off && !sealedDay && !problem;
        if (showDayOff)
        {
            Items.Add(new MenuItem("dayoff", "Day off", true, "dayoff-submenu"));
        }

        // Pause/resume capture
        Items.Add(new MenuItem(isPaused ? "resume" : "pause",
            isPaused ? "Resume capture" : "Pause capture", true));

        Items.Add(new MenuItem("settings", "Settings", true));
        Items.Add(new MenuItem("exit", "Exit", true));
    }

    /// <summary>
    /// The day-off submenu entries.
    /// </summary>
    public static List<MenuItem> DayOffSubmenu() => new()
    {
        new MenuItem("leave", "Leave", true),
        new MenuItem("sick", "Sick", true),
        new MenuItem("holiday", "Holiday", true),
        new MenuItem("weekend", "Weekend", true),
    };
}
