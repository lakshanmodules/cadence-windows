using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Window
{
    /// <summary>
    /// Issue banner: displays warnings and alerts at the top of the window.
    /// </summary>
    public class IssueBanner
    {
        private readonly LedgerProjector _projector;

        public IssueBanner(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        /// <summary>
        /// Get active issues for the current day.
        /// </summary>
        public List<Issue> GetActiveIssues()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var events = _projector.GetEventsForDay(today);
            
            var issues = new List<Issue>();

            // Check for missing logout
            var hasActivity = events.Any(e => e.Type != "day.sealed");
            var hasSealed = events.Any(e => e.Type == "day.sealed");

            if (hasActivity && !hasSealed)
            {
                issues.Add(new Issue
                {
                    Id = "missing-logout",
                    Title = "Day not sealed",
                    Description = "Today has activity but no day.sealed event. You may want to seal the day.",
                    Severity = IssueSeverity.Warning,
                    Dismissed = false
                });
            }

            // Check for backup status
            // In production, this would check the backup store
            // For now, skip

            return issues;
        }

        /// <summary>
        /// Dismiss an issue.
        /// </summary>
        public void Dismiss(string issueId)
        {
            // In production, this would update the store
            // For now, just return
        }

        /// <summary>
        /// Check if any issues are active.
        /// </summary>
        public bool HasActiveIssues()
        {
            return GetActiveIssues().Any(i => !i.Dismissed);
        }
    }

    public class Issue
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IssueSeverity Severity { get; set; }
        public bool Dismissed { get; set; }
    }

    public enum IssueSeverity
    {
        Info,
        Warning,
        Danger
    }
}