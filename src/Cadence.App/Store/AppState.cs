using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Cadence.Core.Backup;
using Cadence.Core.Ledger;
using Cadence.Core.Store;

namespace Cadence.App.Store
{
    /// <summary>
    /// Global application state. Manages the ledger, backup schedule, and app lifecycle.
    /// </summary>
    public class AppState : INotifyPropertyChanged
    {
        private readonly Store _store;
        private readonly LedgerProjector _projector;
        private readonly Backups _backups;
        private DispatcherTimer? _backupTimer;
        private bool _isInitialized;

        public AppState(Store store, LedgerProjector projector, Backups backups)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _backups = backups ?? throw new ArgumentNullException(nameof(backups));
        }

        public LedgerProjector Projector => _projector;
        public Backups Backups => _backups;

        public bool IsInitialized
        {
            get => _isInitialized;
            private set { _isInitialized = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Initialize the app: load ledger, start backup timer.
        /// </summary>
        public void Initialize()
        {
            if (IsInitialized) return;

            // Load all events into projector
            _projector.Load(_store.GetAllEvents());

            // Start backup timer (every 24 hours)
            _backupTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromHours(24)
            };
            _backupTimer.Tick += async (s, e) => await RunBackupAsync();
            _backupTimer.Start();

            IsInitialized = true;
            OnPropertyChanged(nameof(IsInitialized));
        }

        /// <summary>
        /// Run a manual backup.
        /// </summary>
        public async System.Threading.Tasks.Task RunBackupAsync()
        {
            var path = _backups.CreateBackup();
            // Could notify user here
        }

        /// <summary>
        /// Add a new event to the ledger.
        /// </summary>
        public void AddEvent(LedgerEvent evt)
        {
            _store.AppendEvent(evt);
            _projector.AddEvent(evt);
        }

        /// <summary>
        /// Shutdown: stop backup timer, dispose store.
        /// </summary>
        public void Shutdown()
        {
            _backupTimer?.Stop();
            _store.Dispose();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}