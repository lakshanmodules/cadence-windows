using System;
using System.Collections.Generic;

namespace Cadence.Core.Store
{
    /// <summary>
    /// App signals: broadcasts events to registered listeners.
    /// </summary>
    public class AppSignals
    {
        private static AppSignals? _instance;
        private static readonly object _lock = new();

        public static AppSignals Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new AppSignals();
                        }
                    }
                }
                return _instance;
            }
        }

        private readonly Dictionary<string, List<Action<object?>>> _listeners = new();

        public void Subscribe(string signalName, Action<object?> handler)
        {
            if (!_listeners.ContainsKey(signalName))
            {
                _listeners[signalName] = new List<Action<object?>>();
            }
            _listeners[signalName].Add(handler);
        }

        public void Unsubscribe(string signalName, Action<object?> handler)
        {
            if (_listeners.ContainsKey(signalName))
            {
                _listeners[signalName].Remove(handler);
            }
        }

        public void Emit(string signalName, object? data = null)
        {
            if (_listeners.ContainsKey(signalName))
            {
                foreach (var handler in _listeners[signalName])
                {
                    handler(data);
                }
            }
        }

        public void Clear()
        {
            _listeners.Clear();
        }

        // Common signal names
        public const string DaySealed = "day.sealed";
        public const string DayReopened = "day.reopened";
        public const string EventAdded = "event.added";
        public const string BackupCompleted = "backup.completed";
        public const string SettingsChanged = "settings.changed";
        public const string CaptureTriggered = "capture.triggered";
    }
}