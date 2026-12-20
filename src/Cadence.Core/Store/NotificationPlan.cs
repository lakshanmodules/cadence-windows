using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;
using Cadence.Core.Config;

namespace Cadence.Core.Store
{
    /// <summary>
    /// Notification plan: determines when and what notifications to show.
    /// </summary>
    public class NotificationPlan
    {
        private readonly LedgerProjector _projector;
        private readonly Config _config;

        public NotificationPlan(LedgerProjector projector, Config config)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public List<NotificationItem> GetPendingNotifications()
        {
            var notifications = new List<NotificationItem>();
            var today = DateOnly.FromDateTime(DateTime.Now);
            var events = _projector.GetEventsForDay(today);

            // Check for missing day.sealed
            if (events.Any(e => e.Type != "day.sealed") && !events.Any(e => e.Type == "day.sealed"))
            {
                notifications.Add(new NotificationItem
                {
                    Id = "missing-seal",
                    Title = "Day not sealed",
                    Message = "Today has activity but no day.sealed event. You may want to seal the day.",
                    Priority = NotificationPriority.High,
                    CreatedAt = DateTimeOffset.UtcNow,
                    IsRead = false
                });
            }

            // Check for GenAI usage > 15%
            var genaiEvents = events.Where(e => e.Origin.Contains("genai", StringComparison.OrdinalIgnoreCase)).Count();
            var totalEvents = events.Count;
            if (totalEvents > 0)
            {
                var genaiPercent = (double)genaiEvents / totalEvents * 100;
                if (genaiPercent > 15)
                {
                    notifications.Add(new NotificationItem
                    {
                        Id = "genai-mismatch",
                        Title = "GenAI usage above baseline",
                        Message = $"GenAI usage is {genaiPercent:F0}% of your day, above your 15% baseline",
                        Priority = NotificationPriority.Medium,
                        CreatedAt = DateTimeOffset.UtcNow,
                        IsRead = false
                    });
                }
            }

            // Check for plan overflow
            var planAdds = events.Count(e => e.Type == "plan.add");
            var taskResolves = events.Count(e => e.Type == "task.resolve");
            if (events.Any(e => e.Type == "day.sealed") && planAdds > taskResolves)
            {
                notifications.Add(new NotificationItem
                {
                    Id = "plan-overflow",
                    Title = "Plan overflow",
                    Message = $"{today} had more plan items ({planAdds}) than task resolutions ({taskResolves})",
                    Priority = NotificationPriority.Low,
                    CreatedAt = DateTimeOffset.UtcNow,
                    IsRead = false
                });
            }

            return notifications.OrderByDescending(n => n.Priority).ToList();
        }

        public bool ShouldNotify(NotificationItem item)
        {
            // Check if notifications are enabled
            if (!_config.GetBool("app.notifications_enabled", true))
                return false;

            // Check if item is already read
            if (item.IsRead)
                return false;

            return true;
        }

        public void MarkAsRead(string notificationId)
        {
            // In production, this would update the store
            // For now, just return
        }
    }

    public class NotificationItem
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationPriority Priority { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }

    public enum NotificationPriority
    {
        Low,
        Medium,
        High
    }
}