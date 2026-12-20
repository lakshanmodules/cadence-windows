using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Cadence.Core.Ledger;
using Cadence.Core.Model;
using Cadence.Core.Time;

namespace Cadence.App.Log
{
    /// <summary>
    /// Data model for the Log view. Provides grouped log entries with filtering.
    /// </summary>
    public class LogModel : INotifyPropertyChanged
    {
        private readonly LedgerProjector _projector;
        private ObservableCollection<LogDayGroup> _days = new();
        private string _searchText = string.Empty;
        private LogFilter _activeFilter = LogFilter.All;

        public LogModel(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        public ObservableCollection<LogDayGroup> Days
        {
            get => _days;
            set { _days = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); Refresh(); }
        }

        public LogFilter ActiveFilter
        {
            get => _activeFilter;
            set { _activeFilter = value; OnPropertyChanged(); Refresh(); }
        }

        public bool HasEntries => Days.Count > 0;
        public bool HasMatches => Days.Any(d => d.Entries.Count > 0);

        /// <summary>
        /// Refresh the log from the ledger.
        /// </summary>
        public void Refresh()
        {
            var events = _projector.GetAllEvents();
            var filtered = events.Where(MatchesFilter).Where(MatchesSearch).ToList();
            
            var grouped = filtered
                .GroupBy(e => e.Day)
                .OrderByDescending(g => g.Key)
                .Select(g => new LogDayGroup
                {
                    Day = g.Key.ToString(),
                    History = $"{g.Count()} entries",
                    Entries = g
                        .OrderByDescending(e => e.OccurredAt)
                        .Select(e => new LogEntry
                        {
                            Time = e.OccurredAt.ToString("HH:mm"),
                            Title = ExtractTitle(e),
                            Ticket = ExtractTicket(e),
                            Origin = e.Origin,
                            FamilyColor = GetFamilyColor(e),
                        })
                        .ToList()
                })
                .ToList();

            Days = new ObservableCollection<LogDayGroup>(grouped);
            OnPropertyChanged(nameof(HasEntries));
            OnPropertyChanged(nameof(HasMatches));
        }

        private bool MatchesFilter(LedgerEvent e) => _activeFilter switch
        {
            LogFilter.All => true,
            LogFilter.Delivery => e.Type.Contains("delivery") || e.Type.Contains("merge"),
            LogFilter.Reviews => e.Type.Contains("review"),
            LogFilter.Initiative => e.Type.Contains("initiative"),
            LogFilter.Collected => e.Origin == "collector",
            LogFilter.Self => e.Origin == "self",
            LogFilter.Agent => e.Origin == "agent",
            _ => true,
        };

        private bool MatchesSearch(LedgerEvent e)
        {
            if (string.IsNullOrWhiteSpace(_searchText)) return true;
            var search = _searchText.ToLowerInvariant();
            var title = ExtractTitle(e).ToLowerInvariant();
            var ticket = ExtractTicket(e).ToLowerInvariant();
            return title.Contains(search) || ticket.Contains(search);
        }

        private static string ExtractTitle(LedgerEvent e)
        {
            // Extract title from payload or use type
            return e.Type switch
            {
                "merge" => "Merged pull request",
                "review" => "Code review",
                "initiative" => "Initiative update",
                "note" => "Note",
                _ => e.Type.Replace('.', ' ').Replace('_', ' ')
            };
        }

        private static string ExtractTicket(LedgerEvent e)
        {
            // Extract ticket reference from payload
            return ""; // Simplified — full impl would parse payload JSON
        }

        private static string GetFamilyColor(LedgerEvent e)
        {
            return e.Type switch
            {
                "merge" => "#22C98A",
                "review" => "#5B93FF",
                "initiative" => "#FF8438",
                _ => "#636366"
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public enum LogFilter
    {
        All,
        Delivery,
        Reviews,
        Initiative,
        Collected,
        Self,
        Agent,
    }

    public class LogDayGroup
    {
        public string Day { get; set; } = string.Empty;
        public string History { get; set; } = string.Empty;
        public List<LogEntry> Entries { get; set; } = new();
    }

    public class LogEntry
    {
        public string Time { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Ticket { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string FamilyColor { get; set; } = string.Empty;
    }
}