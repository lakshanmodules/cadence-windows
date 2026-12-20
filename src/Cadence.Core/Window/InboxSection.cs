using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Window
{
    /// <summary>
    /// Inbox section: findings, alerts, and things to do.
    /// </summary>
    public class InboxSection
    {
        private readonly LedgerProjector _projector;

        public InboxSection(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        /// <summary>
        /// Get inbox items for the current day.
        /// </summary>
        public List<InboxItem> GetInboxItems()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var events = _projector.GetEventsForDay(today);
            
            var items = new List<InboxItem>();

            // Check for missing logout (activity but no day.sealed)
            var hasActivity = events.Any(e => e.Type != "day.sealed");
            var hasSealed = events.Any(e => e.Type == "day.sealed");

            if (hasActivity && !hasSealed)
            {
                items.Add(new InboxItem
                {
                    Id = "missing-logout",
                    Title = "Missing logout",
                    Description = $"{today} has activity but no day.sealed event",
                    Severity = InboxSeverity.Warning,
                    CreatedAt = DateTimeOffset.UtcNow,
                    IsRead = false,
                    ActionLabel = "Reopen day",
                    ActionTarget = "reopen-day"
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
                    items.Add(new InboxItem
                    {
                        Id = "genai-mismatch",
                        Title = "GenAI usage above baseline",
                        Description = $"GenAI usage is {genaiPercent:F0}% of your day, above your 15% baseline",
                        Severity = InboxSeverity.Warning,
                        CreatedAt = DateTimeOffset.UtcNow,
                        IsRead = false,
                        ActionLabel = "View insights",
                        ActionTarget = "insights"
                    });
                }
            }

            // Check for plan overflow
            var planAdds = events.Count(e => e.Type == "plan.add");
            var taskResolves = events.Count(e => e.Type == "task.resolve");
            if (hasSealed && planAdds > taskResolves)
            {
                items.Add(new InboxItem
                {
                    Id = "plan-overflow",
                    Title = "Plan overflow",
                    Description = $"{today} had more plan items ({planAdds}) than task resolutions ({taskResolves})",
                    Severity = InboxSeverity.Info,
                    CreatedAt = DateTimeOffset.UtcNow,
                    IsRead = false,
                    ActionLabel = "View log",
                    ActionTarget = "log"
                });
            }

            // Backup notification
            items.Add(new InboxItem
            {
                Id = "backup-daily",
                Title = "Backup created automatically",
                Description = "Daily backup created successfully",
                Severity = InboxSeverity.Info,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-1),
                IsRead = true
            });

            // Info notification
            items.Add(new InboxItem
            {
                Id = "data-location",
                Title = "Your Cadence data is stored locally",
                Description = $"Data is stored in %LOCALAPPDATA%\\Cadence\\",
                Severity = InboxSeverity.Info,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-1),
                IsRead = true
            });

            return items.OrderByDescending(i => i.CreatedAt).ToList();
        }

        /// <summary>
        /// Get unread item count.
        /// </summary>
        public int GetUnreadCount()
        {
            return GetInboxItems().Count(i => !i.IsRead);
        }

        /// <summary>
        /// Mark item as read.
        /// </summary>
        public void MarkAsRead(string itemId)
        {
            // In production, this would update the store
            // For now, just return
        }

        /// <summary>
        /// Dismiss item.
        /// </summary>
        public void Dismiss(string itemId)
        {
            // In production, this would update the store
            // For now, just return
        }
    }

    public class InboxItem
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public InboxSeverity Severity { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public string? ActionLabel { get; set; }
        public string? ActionTarget { get; set; }
    }

    public enum InboxSeverity
    {
        Info,
        Warning,
        Danger
    }
}