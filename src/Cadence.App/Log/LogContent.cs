using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Cadence.Core.Ledger;

namespace Cadence.App.Log
{
    /// <summary>
    /// Renders the log content: grouped entries by day with filtering support.
    /// </summary>
    public class LogContent
    {
        private readonly LedgerProjector _projector;
        private readonly LogFilter _filter;
        private readonly StackPanel _container;

        public LogContent(LedgerProjector projector, LogFilter filter, StackPanel container)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _filter = filter ?? throw new ArgumentNullException(nameof(filter));
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        /// <summary>
        /// Refresh the log content from the ledger.
        /// </summary>
        public void Refresh()
        {
            _container.Children.Clear();

            var allEvents = _projector.GetAllEvents();
            var filtered = _filter.Apply(allEvents).ToList();

            if (filtered.Count == 0)
            {
                var emptyMessage = _filter.HasActiveFilters
                    ? "Nothing matches your search or filters."
                    : "Nothing logged yet. Merges, reviews and sessions appear here on their own.";
                
                _container.Children.Add(LogParts.CreateEmptyState(emptyMessage));
                return;
            }

            // Group by day
            var grouped = filtered
                .GroupBy(e => e.Day)
                .OrderByDescending(g => g.Key)
                .ToList();

            foreach (var dayGroup in grouped)
            {
                // Day header
                var header = LogParts.CreateDayHeader(
                    dayGroup.Key.ToString(),
                    dayGroup.Count()
                );
                _container.Children.Add(header);

                // Entries for this day
                var entries = dayGroup
                    .OrderByDescending(e => e.OccurredAt)
                    .ToList();

                foreach (var evt in entries)
                {
                    var logLine = new LogLine(evt);
                    var entryElement = logLine.CreateElement();
                    _container.Children.Add(entryElement);
                }

                // Spacing between days
                _container.Children.Add(new Border { Height = 16 });
            }
        }

        /// <summary>
        /// Update the filter and refresh.
        /// </summary>
        public void UpdateFilter(string searchText, LogFilterMode mode)
        {
            _filter.SearchText = searchText;
            _filter.Mode = mode;
            Refresh();
        }
    }
}