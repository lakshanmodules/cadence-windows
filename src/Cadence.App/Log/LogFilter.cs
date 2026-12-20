using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;

namespace Cadence.App.Log
{
    /// <summary>
    /// Filter logic for the Log view. Applies search and category filters to log entries.
    /// </summary>
    public class LogFilter
    {
        private string _searchText = string.Empty;
        private LogFilterMode _mode = LogFilterMode.All;

        public string SearchText
        {
            get => _searchText;
            set => _searchText = value ?? string.Empty;
        }

        public LogFilterMode Mode
        {
            get => _mode;
            set => _mode = value;
        }

        public bool HasActiveFilters => 
            !string.IsNullOrWhiteSpace(_searchText) || _mode != LogFilterMode.All;

        /// <summary>
        /// Apply filters to a list of log entries.
        /// </summary>
        public IEnumerable<LedgerEvent> Apply(IEnumerable<LedgerEvent> entries)
        {
            var filtered = entries.AsEnumerable();

            // Apply mode filter
            filtered = _mode switch
            {
                LogFilterMode.Delivery => filtered.Where(e => IsDelivery(e)),
                LogFilterMode.Reviews => filtered.Where(e => IsReview(e)),
                LogFilterMode.Initiative => filtered.Where(e => IsInitiative(e)),
                LogFilterMode.Collected => filtered.Where(e => IsCollected(e)),
                LogFilterMode.Self => filtered.Where(e => IsSelf(e)),
                LogFilterMode.Agent => filtered.Where(e => IsAgent(e)),
                _ => filtered
            };

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var search = _searchText.ToLowerInvariant();
                filtered = filtered.Where(e => MatchesSearch(e, search));
            }

            return filtered;
        }

        private static bool IsDelivery(LedgerEvent e) =>
            e.Type.Contains("merge") || e.Type.Contains("delivery") || e.Type.Contains("deploy");

        private static bool IsReview(LedgerEvent e) =>
            e.Type.Contains("review") || e.Type.Contains("comment");

        private static bool IsInitiative(LedgerEvent e) =>
            e.Type.Contains("initiative") || e.Type.Contains("plan.add");

        private static bool IsCollected(LedgerEvent e) =>
            e.Origin.Equals("collector", StringComparison.OrdinalIgnoreCase);

        private static bool IsSelf(LedgerEvent e) =>
            e.Origin.Equals("self", StringComparison.OrdinalIgnoreCase) || 
            e.Origin.Equals("manual", StringComparison.OrdinalIgnoreCase);

        private static bool IsAgent(LedgerEvent e) =>
            e.Origin.Equals("agent", StringComparison.OrdinalIgnoreCase) ||
            e.Origin.Equals("ai", StringComparison.OrdinalIgnoreCase);

        private static bool MatchesSearch(LedgerEvent e, string search)
        {
            // Search in payload, origin, type
            if (e.PayloadJson != null && e.PayloadJson.ToLowerInvariant().Contains(search))
                return true;
            
            if (e.Origin != null && e.Origin.ToLowerInvariant().Contains(search))
                return true;
            
            if (e.Type != null && e.Type.ToLowerInvariant().Contains(search))
                return true;

            return false;
        }
    }

    public enum LogFilterMode
    {
        All,
        Delivery,
        Reviews,
        Initiative,
        Collected,
        Self,
        Agent,
    }
}