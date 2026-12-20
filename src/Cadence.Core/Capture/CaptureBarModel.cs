using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Capture
{
    /// <summary>
    /// Capture bar model: manages the capture bar UI state and recent captures.
    /// </summary>
    public class CaptureBarModel : INotifyPropertyChanged
    {
        private readonly CaptureAdapter _adapter;
        private ObservableCollection<CapturedItem> _recentCaptures = new();
        private string _searchText = string.Empty;
        private bool _isVisible;

        public CaptureBarModel(CaptureAdapter adapter)
        {
            _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
        }

        public ObservableCollection<CapturedItem> RecentCaptures
        {
            get => _recentCaptures;
            set { _recentCaptures = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); FilterCaptures(); }
        }

        public bool IsVisible
        {
            get => _isVisible;
            set { _isVisible = value; OnPropertyChanged(); }
        }

        public void Start()
        {
            Refresh();
        }

        public void Stop()
        {
            // No-op in Core
        }

        public void Refresh()
        {
            var captures = _adapter.GetRecentCaptures(10);
            RecentCaptures = new ObservableCollection<CapturedItem>(captures);
            FilterCaptures();
        }

        private void FilterCaptures()
        {
            if (string.IsNullOrWhiteSpace(_searchText))
                return;

            var filtered = _adapter.GetRecentCaptures(10)
                .Where(c => c.Text.Contains(_searchText, StringComparison.OrdinalIgnoreCase))
                .ToList();

            RecentCaptures = new ObservableCollection<CapturedItem>(filtered);
        }

        public void Capture(string text)
        {
            _adapter.Capture(text);
            Refresh();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}