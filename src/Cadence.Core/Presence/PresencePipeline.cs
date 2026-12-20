using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Presence
{
    /// <summary>
    /// Processes presence data (app focus, activity) into presence spans.
    /// </summary>
    public class PresencePipeline
    {
        private readonly PresenceSource _source;

        public PresencePipeline(PresenceSource source)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
        }

        /// <summary>
        /// Capture current presence and return a span.
        /// </summary>
        public PresenceSpan? Capture()
        {
            var state = _source.GetCurrentState();
            if (state == null)
                return null;

            return new PresenceSpan
            {
                StartedAt = state.Timestamp,
                EndedAt = null, // Still active
                AppName = state.AppName,
                WindowTitle = state.WindowTitle,
                IsFocused = state.IsFocused,
                Duration = TimeSpan.Zero
            };
        }

        /// <summary>
        /// Get presence spans for a specific day.
        /// </summary>
        public List<PresenceSpan> GetSpansForDay(DateOnly day)
        {
            // In production, this would read from a presence store
            // For now, return empty list
            return new List<PresenceSpan>();
        }

        /// <summary>
        /// Get total focused time for a day.
        /// </summary>
        public TimeSpan GetFocusedTimeForDay(DateOnly day)
        {
            var spans = GetSpansForDay(day);
            return spans
                .Where(s => s.IsFocused)
                .Aggregate(TimeSpan.Zero, (total, span) => total + span.Duration);
        }

        /// <summary>
        /// Get app usage breakdown for a day.
        /// </summary>
        public Dictionary<string, TimeSpan> GetAppUsageForDay(DateOnly day)
        {
            var spans = GetSpansForDay(day);
            var usage = new Dictionary<string, TimeSpan>();

            foreach (var span in spans)
            {
                if (!usage.ContainsKey(span.AppName))
                    usage[span.AppName] = TimeSpan.Zero;

                usage[span.AppName] += span.Duration;
            }

            return usage;
        }

        /// <summary>
        /// Check if user is currently focused.
        /// </summary>
        public bool IsCurrentlyFocused()
        {
            var state = _source.GetCurrentState();
            return state?.IsFocused ?? false;
        }

        /// <summary>
        /// Get the currently focused app.
        /// </summary>
        public string? GetCurrentlyFocusedApp()
        {
            var state = _source.GetCurrentState();
            return state?.IsFocused == true ? state.AppName : null;
        }
    }

    /// <summary>
    /// A presence span representing a period of activity.
    /// </summary>
    public class PresenceSpan
    {
        public DateTimeOffset StartedAt { get; set; }
        public DateTimeOffset? EndedAt { get; set; }
        public string AppName { get; set; } = string.Empty;
        public string WindowTitle { get; set; } = string.Empty;
        public bool IsFocused { get; set; }
        public TimeSpan Duration { get; set; }
    }
}