using System;

namespace Cadence.Core.Panel;

/// <summary>
/// Pause and resume state, so the panel can say "Capture paused until".
/// Matches macOS Cadence Panel.CapturePause.
/// </summary>
public sealed class CapturePause
{
    public bool IsPaused { get; init; }
    public string? PausedUntil { get; init; } // "15:00" or null
    public DateTimeOffset? ResumeAt { get; init; }

    public CapturePause() { }

    public CapturePause(bool isPaused, string? pausedUntil = null, DateTimeOffset? resumeAt = null)
    {
        IsPaused = isPaused;
        PausedUntil = pausedUntil;
        ResumeAt = resumeAt;
    }

    public string NoteText =>
        IsPaused
            ? PausedUntil != null
                ? $"Capture paused until {PausedUntil}."
                : "Capture paused."
            : string.Empty;
}
