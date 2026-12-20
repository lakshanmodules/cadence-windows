using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Threading;

namespace Cadence.App.Panel
{
    /// <summary>
    /// Capture pause: temporarily disable capture (e.g., during meetings or presentations).
    /// </summary>
    public class CapturePause : INotifyPropertyChanged
    {
        private readonly DispatcherTimer _timer;
        private bool _isPaused;
        private DateTime _pauseStartedAt;
        private DateTime? _pauseEndsAt;

        public CapturePause()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += OnTimerTick;
        }

        public bool IsPaused
        {
            get => _isPaused;
            private set 
            { 
                _isPaused = value; 
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public DateTime PauseStartedAt => _pauseStartedAt;
        public DateTime? PauseEndsAt => _pauseEndsAt;

        public string StatusText
        {
            get
            {
                if (!IsPaused)
                    return "Capture active";

                if (_pauseEndsAt.HasValue)
                {
                    var remaining = _pauseEndsAt.Value - DateTime.Now;
                    if (remaining > TimeSpan.Zero)
                        return $"Paused for {remaining:mm\\:ss}";
                    else
                        return "Pause ended";
                }

                return "Paused indefinitely";
            }
        }

        /// <summary>
        /// Pause capture for a specific duration.
        /// </summary>
        public void PauseFor(TimeSpan duration)
        {
            IsPaused = true;
            _pauseStartedAt = DateTime.Now;
            _pauseEndsAt = DateTime.Now.Add(duration);
            _timer.Start();
        }

        /// <summary>
        /// Pause capture indefinitely.
        /// </summary>
        public void PauseIndefinitely()
        {
            IsPaused = true;
            _pauseStartedAt = DateTime.Now;
            _pauseEndsAt = null;
            _timer.Stop();
        }

        /// <summary>
        /// Resume capture.
        /// </summary>
        public void Resume()
        {
            IsPaused = false;
            _pauseStartedAt = default;
            _pauseEndsAt = null;
            _timer.Stop();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            OnPropertyChanged(nameof(StatusText));

            if (_pauseEndsAt.HasValue && DateTime.Now >= _pauseEndsAt.Value)
            {
                Resume();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}