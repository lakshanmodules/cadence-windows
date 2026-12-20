using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Cadence.Core.Time;

namespace Cadence.Core.Presence
{
    /// <summary>
    /// Reads and writes presence state to a JSON file.
    /// </summary>
    public class PresenceStateFile
    {
        private static readonly string StateFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence",
            "presence-state.json"
        );

        private PresenceState? _state;

        /// <summary>
        /// Read presence state from disk.
        /// </summary>
        public PresenceState? Read()
        {
            if (_state != null)
                return _state;

            try
            {
                if (File.Exists(StateFilePath))
                {
                    var json = File.ReadAllText(StateFilePath);
                    _state = JsonSerializer.Deserialize<PresenceState>(json);
                }
            }
            catch
            {
                _state = null;
            }

            return _state;
        }

        /// <summary>
        /// Write presence state to disk.
        /// </summary>
        public void Write(PresenceState state)
        {
            _state = state;

            try
            {
                var directory = Path.GetDirectoryName(StateFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var json = JsonSerializer.Serialize(state, options);
                File.WriteAllText(StateFilePath, json);
            }
            catch
            {
                // If writing fails, silently ignore
            }
        }

        /// <summary>
        /// Update the last activity timestamp.
        /// </summary>
        public void UpdateLastActivity()
        {
            var state = Read() ?? new PresenceState();
            state.LastActivity = DateTimeOffset.UtcNow;
            Write(state);
        }

        /// <summary>
        /// Check if user was active within the last N minutes.
        /// </summary>
        public bool WasActiveRecently(int minutes = 5)
        {
            var state = Read();
            if (state == null)
                return false;

            var threshold = DateTimeOffset.UtcNow.AddMinutes(-minutes);
            return state.LastActivity > threshold;
        }

        /// <summary>
        /// Get the current presence state or a default.
        /// </summary>
        public PresenceState GetOrCreate()
        {
            return Read() ?? new PresenceState
            {
                LastActivity = DateTimeOffset.UtcNow,
                IsFocused = false,
                AppName = string.Empty,
                WindowTitle = string.Empty
            };
        }
    }

    /// <summary>
    /// Presence state model.
    /// </summary>
    public class PresenceState
    {
        public DateTimeOffset LastActivity { get; set; }
        public bool IsFocused { get; set; }
        public string AppName { get; set; } = string.Empty;
        public string WindowTitle { get; set; } = string.Empty;
    }
}