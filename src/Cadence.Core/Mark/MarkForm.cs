using System;

namespace Cadence.Core.Mark;

/// <summary>
/// A pure description of the mark state: water level, ring, arcs, centre, disc, colour.
/// No WPF, no rendering — just values the renderer maps to pixels.
/// Matches macOS Cadence MarkForm.
/// </summary>
public sealed class MarkForm
{
    /// <summary>Water fill level inside the ring, 0–1.</summary>
    public double Water { get; init; }

    /// <summary>Ring opacity, 0–1.</summary>
    public double Ring { get; init; }

    /// <summary>Arc segments drawn, 0–1.</summary>
    public double Arcs { get; init; }

    /// <summary>Centre dot, 0–1.</summary>
    public double Centre { get; init; }

    /// <summary>Solid disc, 0–1.</summary>
    public double Disc { get; init; }

    /// <summary>Colour brush key, e.g. "ColorGood", "ColorWarn", "ColorAccent", "ColorTrack".</summary>
    public string ColourRole { get; init; } = string.Empty;

    /// <summary>Ring-only mode: no text, no water fill.</summary>
    public bool Discreet { get; init; }

    /// <summary>High contrast: thicker strokes, full opacity.</summary>
    public bool HighContrast { get; init; }

    /// <summary>Build a MarkForm from a day state via the specimen table.</summary>
    public static MarkForm FromState(Day.DayStory.DayState state) =>
        FromSpecimen(MarkSpecimens.For(state));

    /// <summary>Build a MarkForm from a MarkSpecimen. Pure: specimen → form.</summary>
    public static MarkForm FromSpecimen(MarkSpecimen specimen) =>
        new()
        {
            Water = specimen.Channel(MarkChannel.Water),
            Ring = specimen.Channel(MarkChannel.Ring),
            Arcs = specimen.Channel(MarkChannel.Arcs),
            Centre = specimen.Channel(MarkChannel.Centre),
            Disc = specimen.Channel(MarkChannel.Disc),
            ColourRole = specimen.ColourRole,
            Discreet = specimen.Discreet,
            HighContrast = specimen.HighContrast,
        };
}
