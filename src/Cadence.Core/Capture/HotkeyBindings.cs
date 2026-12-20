using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace Cadence.Core.Capture
{
    /// <summary>
    /// Hotkey bindings: global hotkey registration and management.
    /// </summary>
    public class HotkeyBindings
    {
        private const int WM_HOTKEY = 0x0312;
        private const int MOD_ALT = 0x0001;
        private const int MOD_CONTROL = 0x0002;
        private const int MOD_SHIFT = 0x0004;
        private const int MOD_WIN = 0x0008;

        private readonly CaptureAdapter _adapter;
        private readonly Dictionary<int, HotkeyInfo> _bindings = new();
        private int _nextId = 1;

        public HotkeyBindings(CaptureAdapter adapter)
        {
            _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
        }

        public void Register(string hotkey, Action callback)
        {
            var (mods, key) = ParseHotkey(hotkey);
            var id = _nextId++;

            if (RegisterHotKey(IntPtr.Zero, id, mods, key))
            {
                _bindings[id] = new HotkeyInfo
                {
                    Id = id,
                    Hotkey = hotkey,
                    Callback = callback,
                    Modifiers = mods,
                    Key = key
                };
            }
        }

        public void Unregister(string hotkey)
        {
            var keysToRemove = new List<int>();
            foreach (var kvp in _bindings)
            {
                if (kvp.Value.Hotkey == hotkey)
                {
                    UnregisterHotKey(IntPtr.Zero, kvp.Key);
                    keysToRemove.Add(kvp.Key);
                }
            }

            foreach (var key in keysToRemove)
            {
                _bindings.Remove(key);
            }
        }

        public void UnregisterAll()
        {
            foreach (var kvp in _bindings)
            {
                UnregisterHotKey(IntPtr.Zero, kvp.Key);
            }
            _bindings.Clear();
        }

        public bool HandleHotkey(int id)
        {
            if (_bindings.ContainsKey(id))
            {
                _bindings[id].Callback?.Invoke();
                return true;
            }
            return false;
        }

        public List<string> GetRegisteredHotkeys()
        {
            var hotkeys = new List<string>();
            foreach (var kvp in _bindings)
            {
                hotkeys.Add(kvp.Value.Hotkey);
            }
            return hotkeys;
        }

        private static (int mods, uint key) ParseHotkey(string hotkey)
        {
            var parts = hotkey.Split('+');
            var mods = 0;
            uint key = 0;

            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                switch (trimmed.ToUpperInvariant())
                {
                    case "CTRL":
                    case "CONTROL":
                        mods |= MOD_CONTROL;
                        break;
                    case "ALT":
                        mods |= MOD_ALT;
                        break;
                    case "SHIFT":
                        mods |= MOD_SHIFT;
                        break;
                    case "WIN":
                    case "WINDOWS":
                        mods |= MOD_WIN;
                        break;
                    default:
                        if (trimmed.Length == 1)
                        {
                            key = (uint)char.ToUpper(trimmed[0]);
                        }
                        else if (Enum.TryParse<Key>(trimmed, true, out var keyEnum))
                        {
                            key = (uint)KeyInterop.VirtualKeyFromKey(keyEnum);
                        }
                        break;
                }
            }

            return (mods, key);
        }

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    }

    public class HotkeyInfo
    {
        public int Id { get; set; }
        public string Hotkey { get; set; } = string.Empty;
        public Action? Callback { get; set; }
        public int Modifiers { get; set; }
        public uint Key { get; set; }
    }
}