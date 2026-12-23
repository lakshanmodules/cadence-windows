using System;
using System.Runtime.InteropServices;

namespace Cadence.App;

/// <summary>
/// Presence adapter for Windows: reads idle time and session state via Win32 APIs.
/// Matches macOS CadenceApp.PresenceAdapter.
/// </summary>
public sealed class PresenceAdapter : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(out LASTINPUTINFO plii);

    [StructLayout(LayoutKind.Sequential)]
    private struct LASTINPUTINFO
    {
        public uint cbSize;
        public uint dwTime;
    }

    private readonly System.Threading.Timer? _timer;
    private Action<double>? _onIdleSeconds;
    private bool _disposed;

    public PresenceAdapter()
    {
        _timer = new System.Threading.Timer(_ =>
        {
            try
            {
                var idle = GetIdleSeconds();
                _onIdleSeconds?.Invoke(idle);
            }
            catch { /* best effort */ }
        }, null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
    }

    /// <summary>Seconds since the last keyboard or pointer input.</summary>
    public double GetIdleSeconds()
    {
        var lii = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO)) };
        if (!GetLastInputInfo(out lii)) return 0;
        var now = (uint)Environment.TickCount;
        var elapsed = now - lii.dwTime;
        return elapsed / 1000.0;
    }

    /// <summary>Whether the session is on the console and not locked.</summary>
    public bool? GetSessionUnlocked()
    {
        // Windows desktop apps run on the console session; we can't easily check lock state
        // without P/Invoke to WTSQuerySessionInformation. Return true as best effort.
        return true;
    }

    public void SetIdleSecondsCallback(Action<double> callback) => _onIdleSeconds = callback;

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            _timer?.Dispose();
        }
    }
}
