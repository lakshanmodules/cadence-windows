using System;
using System.Runtime.InteropServices;

namespace Cadence.Core.Presence;

/// <summary>
/// Windows presence source — tracks user idle/active state via GetLastInputInfo.
/// Matches macOS Cadence Presence.PresenceSource.
/// </summary>
public sealed class PresenceSource : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(out LastInputInfo plii);

    [StructLayout(LayoutKind.Sequential)]
    private struct LastInputInfo
    {
        public uint cbSize;
        public uint dwTime;
    }

    private readonly TimeSpan _idleThreshold;
    private bool _disposed;

    public PresenceSource(TimeSpan? idleThreshold = null)
    {
        _idleThreshold = idleThreshold ?? TimeSpan.FromMinutes(5);
    }

    /// <summary>Milliseconds since last user input.</summary>
    public int LastInputMilliseconds
    {
        get
        {
            var info = new LastInputInfo { cbSize = (uint)Marshal.SizeOf<LastInputInfo>() };
            if (!GetLastInputInfo(out info))
                return 0;
            var now = Environment.TickCount;
            var last = unchecked((int)info.dwTime);
            var elapsed = unchecked(now - last);
            return elapsed < 0 ? 0 : elapsed;
        }
    }

    /// <summary>Whether the user is currently idle (beyond threshold).</summary>
    public bool IsIdle => LastInputMilliseconds > (int)_idleThreshold.TotalMilliseconds;

    /// <summary>Whether the user is currently active.</summary>
    public bool IsActive => !IsIdle;

    /// <summary>Idle time as a TimeSpan.</summary>
    public TimeSpan IdleTime => TimeSpan.FromMilliseconds(LastInputMilliseconds);

    public void Dispose() { }
}
