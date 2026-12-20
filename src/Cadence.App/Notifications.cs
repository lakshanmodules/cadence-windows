using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Cadence.App;

/// <summary>
/// Windows toast notifications with actions.
/// Matches macOS CadenceApp.Notifications (native macOS notifications).
/// </summary>
public static class Notifications
{
    /// <summary>
    /// Show a simple notification.
    /// </summary>
    public static void Show(string title, string body)
    {
        try
        {
            using var icon = new NotifyIcon
            {
                Visible = true,
                Icon = SystemIcons.Application,
            };
            icon.ShowBalloonTip(5000, title, body, ToolTipIcon.Info);
        }
        catch { /* best effort */ }
    }

    /// <summary>
    /// Show a notification with actions.
    /// </summary>
    public static void ShowWithActions(string title, string body, List<NotificationAction> actions)
    {
        try
        {
            using var icon = new NotifyIcon
            {
                Visible = true,
                Icon = SystemIcons.Application,
            };

            // In a real implementation, this would use Windows Toast Notifications API
            // with action buttons. For now, we'll just show a simple notification
            // and log that actions would be available.
            icon.ShowBalloonTip(5000, title, body, ToolTipIcon.Info);

            foreach (var action in actions)
            {
                Console.WriteLine($"[Notifications] Action available: {action.Label}");
            }
        }
        catch { /* best effort */ }
    }

    /// <summary>
    /// Show a plan reminder notification.
    /// </summary>
    public static void ShowPlanReminder(string day)
    {
        var actions = new List<NotificationAction>
        {
            new("Plan now", () => OpenCadence()),
            new("In 30 min", () => ScheduleIn30Min()),
            new("Skip today", () => SkipToday()),
        };

        ShowWithActions("Time to plan your day", $"Open Cadence to plan {day}", actions);
    }

    /// <summary>
    /// Show a wrap-up reminder notification.
    /// </summary>
    public static void ShowWrapUpReminder(string day)
    {
        var actions = new List<NotificationAction>
        {
            new("Wrap up", () => OpenCadence()),
            new("In 30 min", () => ScheduleIn30Min()),
        };

        ShowWithActions("Time to wrap up", $"Open Cadence to wrap up {day}", actions);
    }

    /// <summary>
    /// Show a source notification.
    /// </summary>
    public static void ShowSourceNotification(string sourceName, int count)
    {
        var actions = new List<NotificationAction>
        {
            new("Open Sources", () => OpenCadence()),
        };

        ShowWithActions($"{sourceName} updated", $"{count} new items found", actions);
    }

    private static void OpenCadence()
    {
        // In a real implementation, this would open the Cadence app
        Console.WriteLine("[Notifications] Opening Cadence");
    }

    private static void ScheduleIn30Min()
    {
        // In a real implementation, this would schedule a notification in 30 minutes
        Console.WriteLine("[Notifications] Scheduling notification in 30 minutes");
    }

    private static void SkipToday()
    {
        // In a real implementation, this would skip today's notification
        Console.WriteLine("[Notifications] Skipping today's notification");
    }
}

/// <summary>
/// A notification action.
/// </summary>
public sealed class NotificationAction
{
    public string Label { get; }
    public Action Callback { get; }

    public NotificationAction(string label, Action callback)
    {
        Label = label;
        Callback = callback;
    }
}
