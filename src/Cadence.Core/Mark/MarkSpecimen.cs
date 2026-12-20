using System;
using System.Collections.Generic;

namespace Cadence.Core.Mark;

/// <summary>
/// A mark channel value: 0 = absent, 1 = full.
/// Matches macOS Cadence Mark: water, ring, arcs, centre, disc.
/// </summary>
public enum MarkChannel
{
    Water,    // fill level inside the ring (0–1)
    Ring,     // ring opacity (0–1)
    Arcs,     // arc segments drawn (0–1)
    Centre,   // centre dot (0–1)
    Disc,     // solid disc (0–1)
}

/// <summary>
/// One mark specimen: the pure description of a day state as a mark.
/// Matches macOS Cadence MarkSpecimen: the state, its channels and its colour role.
/// </summary>
public sealed class MarkSpecimen
{
    public Day.DayStory.DayState State { get; init; }
    public string Name { get; init; } = string.Empty;
    public Dictionary<MarkChannel, double> Channels { get; init; } = new();
    public string ColourRole { get; init; } = string.Empty;
    public bool Discreet { get; init; }
    public bool HighContrast { get; init; }

    public double Channel(MarkChannel c) => Channels.TryGetValue(c, out var v) ? v : 0;
}

/// <summary>
/// The 24 mark specimens — one per day state. Pure data, unit-testable.
/// Matches macOS Cadence MarkSpecimen.swift (222 lines).
/// </summary>
public static class MarkSpecimens
{
    private static readonly Dictionary<Day.DayStory.DayState, MarkSpecimen> _byState = new();

    static MarkSpecimens()
    {
        static MarkSpecimen S(
            Day.DayStory.DayState state, string name,
            double water, double ring, double arcs, double centre, double disc,
            string colourRole, bool discreet = false, bool highContrast = false)
        {
            var s = new MarkSpecimen
            {
                State = state,
                Name = name,
                ColourRole = colourRole,
                Discreet = discreet,
                HighContrast = highContrast,
            };
            s.Channels[MarkChannel.Water] = water;
            s.Channels[MarkChannel.Ring] = ring;
            s.Channels[MarkChannel.Arcs] = arcs;
            s.Channels[MarkChannel.Centre] = centre;
            s.Channels[MarkChannel.Disc] = disc;
            return s;
        }

        _byState[Day.DayStory.DayState.StoreProblem] = S(Day.DayStory.DayState.StoreProblem, "Store problem",
            water: 0, ring: 1, arcs: 0, centre: 0, disc: 0, colourRole: "ColorWarn");
        _byState[Day.DayStory.DayState.Paused] = S(Day.DayStory.DayState.Paused, "Paused",
            water: 0.25, ring: 0.6, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack");
        _byState[Day.DayStory.DayState.Sealed] = S(Day.DayStory.DayState.Sealed, "Sealed",
            water: 1, ring: 1, arcs: 0, centre: 1, disc: 0, colourRole: "ColorGood");
        _byState[Day.DayStory.DayState.EditedAfterWrapUp] = S(Day.DayStory.DayState.EditedAfterWrapUp, "Edited after wrap-up",
            water: 1, ring: 1, arcs: 0.5, centre: 1, disc: 0, colourRole: "ColorGood");
        _byState[Day.DayStory.DayState.YesterdayOpen] = S(Day.DayStory.DayState.YesterdayOpen, "Yesterday open",
            water: 0.5, ring: 0.7, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack");
        _byState[Day.DayStory.DayState.ClosedUnsealed] = S(Day.DayStory.DayState.ClosedUnsealed, "Closed unsealed",
            water: 0.7, ring: 0.7, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack");
        _byState[Day.DayStory.DayState.Leave] = S(Day.DayStory.DayState.Leave, "Leave",
            water: 0, ring: 0.5, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack", discreet: true);
        _byState[Day.DayStory.DayState.Sick] = S(Day.DayStory.DayState.Sick, "Sick",
            water: 0, ring: 0.5, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack", discreet: true);
        _byState[Day.DayStory.DayState.Holiday] = S(Day.DayStory.DayState.Holiday, "Holiday",
            water: 0, ring: 0.5, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack", discreet: true);
        _byState[Day.DayStory.DayState.Weekend] = S(Day.DayStory.DayState.Weekend, "Weekend",
            water: 0, ring: 0.5, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack", discreet: true);
        _byState[Day.DayStory.DayState.FirstRun] = S(Day.DayStory.DayState.FirstRun, "First run",
            water: 0, ring: 0.7, arcs: 0, centre: 0.5, disc: 0, colourRole: "ColorAccent");
        _byState[Day.DayStory.DayState.FirstSync] = S(Day.DayStory.DayState.FirstSync, "First sync",
            water: 0.3, ring: 0.7, arcs: 0, centre: 0.5, disc: 0, colourRole: "ColorAccent");
        _byState[Day.DayStory.DayState.Learning] = S(Day.DayStory.DayState.Learning, "Learning",
            water: 0.4, ring: 0.7, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack");
        _byState[Day.DayStory.DayState.SourceBehind] = S(Day.DayStory.DayState.SourceBehind, "Source behind",
            water: 0.4, ring: 0.7, arcs: 0.5, centre: 0, disc: 0, colourRole: "ColorWarn");
        _byState[Day.DayStory.DayState.OnCall] = S(Day.DayStory.DayState.OnCall, "On call",
            water: 0.5, ring: 0.8, arcs: 0, centre: 0.5, disc: 0, colourRole: "ColorWarn");
        _byState[Day.DayStory.DayState.WrapUpDue] = S(Day.DayStory.DayState.WrapUpDue, "Wrap-up due",
            water: 0.7, ring: 0.9, arcs: 0.5, centre: 0.5, disc: 0, colourRole: "ColorAccent");
        _byState[Day.DayStory.DayState.NothingLogged] = S(Day.DayStory.DayState.NothingLogged, "Nothing logged",
            water: 0.15, ring: 0.6, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack");
        _byState[Day.DayStory.DayState.PlanSettled] = S(Day.DayStory.DayState.PlanSettled, "Plan settled",
            water: 1, ring: 1, arcs: 0, centre: 1, disc: 0, colourRole: "ColorGood");
        _byState[Day.DayStory.DayState.Morning] = S(Day.DayStory.DayState.Morning, "Morning",
            water: 0.3, ring: 0.7, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack");
        _byState[Day.DayStory.DayState.Planned] = S(Day.DayStory.DayState.Planned, "Planned",
            water: 0.5, ring: 0.8, arcs: 0, centre: 0.5, disc: 0, colourRole: "ColorTrack");
        _byState[Day.DayStory.DayState.InRhythm] = S(Day.DayStory.DayState.InRhythm, "In rhythm",
            water: 1, ring: 1, arcs: 0, centre: 1, disc: 0, colourRole: "ColorGood");
        _byState[Day.DayStory.DayState.MoreThanUsual] = S(Day.DayStory.DayState.MoreThanUsual, "More than usual",
            water: 1, ring: 1, arcs: 0, centre: 1, disc: 0.5, colourRole: "ColorGood");
        _byState[Day.DayStory.DayState.FewerThanUsual] = S(Day.DayStory.DayState.FewerThanUsual, "Fewer than usual",
            water: 0.4, ring: 0.7, arcs: 0, centre: 0, disc: 0, colourRole: "ColorTrack");

        // Verify all 24 states covered
        var allStates = Enum.GetValues<Day.DayStory.DayState>();
        foreach (var state in allStates)
        {
            if (!_byState.ContainsKey(state))
                throw new InvalidOperationException($"No mark specimen for {state}");
        }
    }

    public static MarkSpecimen For(Day.DayStory.DayState state) =>
        _byState.TryGetValue(state, out var s) ? s : _byState[Day.DayStory.DayState.StoreProblem];

    public static IEnumerable<MarkSpecimen> All => _byState.Values;
}
