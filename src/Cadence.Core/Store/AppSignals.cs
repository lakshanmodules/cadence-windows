using System;

namespace Cadence.Core.Store;

/// <summary>
/// The small cross-surface signals (logged, sealed, ticked) that drive sounds and announcements.
/// Matches macOS Cadence Store.AppSignals.
/// </summary>
public static class AppSignals
{
    public static event EventHandler<LoggedEventArgs>? Logged;
    public static event EventHandler<SealedEventArgs>? Sealed;
    public static event EventHandler<TickedEventArgs>? Ticked;

    public static void RaiseLogged(string entryId, string day)
    {
        Logged?.Invoke(null, new LoggedEventArgs(entryId, day));
    }

    public static void RaiseSealed(string day, string witnessCode)
    {
        Sealed?.Invoke(null, new SealedEventArgs(day, witnessCode));
    }

    public static void RaiseTicked(string taskId, int count)
    {
        Ticked?.Invoke(null, new TickedEventArgs(taskId, count));
    }
}

public sealed class LoggedEventArgs : EventArgs
{
    public string EntryId { get; }
    public string Day { get; }
    public LoggedEventArgs(string entryId, string day) { EntryId = entryId; Day = day; }
}

public sealed class SealedEventArgs : EventArgs
{
    public string Day { get; }
    public string WitnessCode { get; }
    public SealedEventArgs(string day, string witnessCode) { Day = day; WitnessCode = witnessCode; }
}

public sealed class TickedEventArgs : EventArgs
{
    public string TaskId { get; }
    public int Count { get; }
    public TickedEventArgs(string taskId, int count) { TaskId = taskId; Count = count; }
}
