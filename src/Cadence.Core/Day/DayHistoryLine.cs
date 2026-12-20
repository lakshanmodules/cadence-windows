namespace Cadence.Core.Day;

/// <summary>
/// The per-day history line the Log and Today show.
/// Matches macOS Cadence Store.DayHistoryLine.
/// </summary>
public sealed class DayHistoryLine
{
    public string Date { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // day.sealed or day.reopened
    public string? At { get; set; } // HH:MM local time
    public string? Actor { get; set; }
}
