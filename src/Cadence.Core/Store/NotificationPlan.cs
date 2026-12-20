using System;
using System.Collections.Generic;

namespace Cadence.Core.Store;

/// <summary>
/// Notification plan for reminders and wrap-up.
/// Matches macOS CadenceUI/Store/NotificationPlan.swift.
/// </summary>
public sealed class NotificationPlan
{
    private readonly Store _store;
    private readonly string _reminderTime;
    private readonly string _wrapUpTime;

    public NotificationPlan(Store store, string reminderTime = "17:30", string wrapUpTime = "18:00")
    {
        _store = store;
        _reminderTime = reminderTime;
        _wrapUpTime = wrapUpTime;
    }

    /// <summary>
    /// Get the next seven workdays with scheduled notifications.
    /// </summary>
    public List<ScheduledNotification> GetNextSevenWorkdays()
    {
        var notifications = new List<ScheduledNotification>();
        var today = DateTimeOffset.UtcNow.Date;

        for (int i = 1; i <= 7; i++)
        {
            var date = today.AddDays(i);
            
            // Skip weekends
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                continue;

            // Check if day is declared off
            if (IsDayOff(date.ToString("yyyy-MM-dd")))
                continue;

            // Add reminder notification
            var reminderTime = ParseTime(_reminderTime);
            var reminderOffset = date.Add(reminderTime);
            notifications.Add(new ScheduledNotification
            {
                Id = $"reminder_{date:yyyy-MM-dd}",
                Type = "reminder",
                Title = "Time to plan your day",
                Body = "Open Cadence to plan your day",
                ScheduledTime = reminderOffset,
            });

            // Add wrap-up notification
            var wrapUpTime = ParseTime(_wrapUpTime);
            var wrapUpOffset = date.Add(wrapUpTime);
            notifications.Add(new ScheduledNotification
            {
                Id = $"wrapup_{date:yyyy-MM-dd}",
                Type = "wrapup",
                Title = "Time to wrap up",
                Body = "Open Cadence to wrap up your day",
                ScheduledTime = wrapUpOffset,
            });
        }

        return notifications;
    }

    private bool IsDayOff(string day)
    {
        var events = _store.ReadLedger(day);
        return events.Any(e => e.Type == "day.declared");
    }

    private static TimeSpan ParseTime(string time)
    {
        if (TimeSpan.TryParse(time, out var result))
            return result;
        return TimeSpan.FromHours(17.5); // Default to 17:30
    }
}

public sealed class ScheduledNotification
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // "reminder" or "wrapup"
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTimeOffset ScheduledTime { get; set; }
}