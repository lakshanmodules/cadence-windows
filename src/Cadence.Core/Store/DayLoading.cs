using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Store
{
    /// <summary>
    /// Day loading: manages loading state for day views.
    /// </summary>
    public class DayLoading
    {
        private readonly LedgerProjector _projector;
        private bool _isLoading;
        private DateOnly? _loadingDay;

        public DayLoading(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        public bool IsLoading
        {
            get => _isLoading;
            private set => _isLoading = value;
        }

        public DateOnly? LoadingDay => _loadingDay;

        public LoadingState LoadDay(DateOnly day)
        {
            if (IsLoading)
                return LoadingState.AlreadyLoading;

            _isLoading = true;
            _loadingDay = day;

            try
            {
                var events = _projector.GetEventsForDay(day);
                var state = new LoadingState
                {
                    Success = true,
                    Day = day,
                    EventCount = events.Count,
                    Message = $"Loaded {events.Count} events for {day}"
                };
                return state;
            }
            catch (Exception ex)
            {
                return new LoadingState
                {
                    Success = false,
                    Day = day,
                    EventCount = 0,
                    Message = $"Failed to load day: {ex.Message}"
                };
            }
            finally
            {
                _isLoading = false;
                _loadingDay = null;
            }
        }

        public LoadingState LoadRecentDays(int days = 7)
        {
            if (IsLoading)
                return LoadingState.AlreadyLoading;

            _isLoading = true;

            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                var startDate = today.AddDays(-(days - 1));
                var events = _projector.GetAllEvents()
                    .Where(e => e.Day >= startDate && e.Day <= today)
                    .ToList();

                return new LoadingState
                {
                    Success = true,
                    Day = today,
                    EventCount = events.Count,
                    Message = $"Loaded {events.Count} events for last {days} days"
                };
            }
            catch (Exception ex)
            {
                return new LoadingState
                {
                    Success = false,
                    Day = DateOnly.FromDateTime(DateTime.Now),
                    EventCount = 0,
                    Message = $"Failed to load recent days: {ex.Message}"
                };
            }
            finally
            {
                _isLoading = false;
                _loadingDay = null;
            }
        }
    }

    public class LoadingState
    {
        public bool Success { get; set; }
        public DateOnly Day { get; set; }
        public int EventCount { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public enum LoadingStateEnum
    {
        NotLoading,
        Loading,
        AlreadyLoading
    }
}