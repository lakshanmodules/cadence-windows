using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Store;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.App;

/// <summary>
/// Notification scheduler: schedules reminders and wrap-up notifications.
/// Matches macOS CadenceUI.NotificationScheduler.
/// </summary>
public sealed class NotificationScheduler : IDisposable
{
    private readonly StoreDb _store;
    private readonly NotificationPlan _plan;
    private System.Threading.Timer? _timer;
    private bool _disposed;

    public NotificationScheduler(StoreDb store)
    {
        _store = store;
        _plan = new NotificationPlan(store);
    }

    /// <summary>
    /// Start scheduling notifications for the next seven workdays.
    /// </summary>
    public void Start()
    {
        // Schedule initial notifications
        ScheduleNotifications();

        // Reschedule every hour to catch day boundaries
        _timer = new System.Threading.Timer(_ =>
        {
            try
            {
                ScheduleNotifications();
            }
            catch
            {
                // Best effort - notifications are optional
            }
        }, null, TimeSpan.FromHours(1), TimeSpan.FromHours(1));
    }

    /// <summary>
    /// Stop scheduling notifications.
    /// </summary>
    public void Stop()
    {
        _timer?.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
        _timer?.Dispose();
        _timer = null;
    }

    /// <summary>
    /// Schedule notifications for the next seven workdays.
    /// </summary>
    private void ScheduleNotifications()
    {
        var notifications = _plan.GetNextSevenWorkdays();

        foreach (var notification in notifications)
        {
            // In a real implementation, this would use Windows Toast Notifications API
            // For now, we'll just log that notifications would be scheduled
            Console.WriteLine($"[NotificationScheduler] Scheduled {notification.Type} notification for {notification.ScheduledTime:yyyy-MM-dd HH:mm}");
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            Stop();
            _disposed = true;
        }
    }
}