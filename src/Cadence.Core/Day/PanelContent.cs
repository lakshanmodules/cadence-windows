using System;
using System.Collections.Generic;
using System.Linq;

namespace Cadence.Core.Day;

/// <summary>
/// Task status as shown in the panel and Today. Matches macOS Cadence TaskStatus.
/// PlanTask.Status is a string ("open", "done", "slipped", "dropped"); this enum
/// gives the panel a type-safe view of the same values.
/// </summary>
public enum TaskStatus
{
    Open,
    Done,
    Slipped,
    Dropped,
    Moved,
}

public static class TaskStatusExtensions
{
    public static TaskStatus FromPlanTaskStatus(string? status) => status switch
    {
        "done" => TaskStatus.Done,
        "slipped" => TaskStatus.Slipped,
        "dropped" => TaskStatus.Dropped,
        "moved" => TaskStatus.Moved,
        _ => TaskStatus.Open,
    };

    public static string ToPlanTaskStatus(this TaskStatus status) => status switch
    {
        TaskStatus.Done => "done",
        TaskStatus.Slipped => "slipped",
        TaskStatus.Dropped => "dropped",
        TaskStatus.Moved => "moved",
        _ => "open",
    };
}

/// <summary>
/// Everything the panel reads, already taken from the store and the app. Pure data —
/// no WPF dependency, so every panel state can be unit-tested.
/// Matches macOS Cadence Panel.PanelInput.
/// </summary>
public sealed record PanelInput
{
    /// <summary>Nil before the first read.</summary>
    public DayStory? Story { get; init; }
    public string Date { get; init; } = string.Empty;
    /// <summary>The day's plan in plan order.</summary>
    public List<Model.PlanTask> Plan { get; init; } = new();
    /// <summary>Tasks carried in while the plan is not committed.</summary>
    public List<Model.PlanTask> Carried { get; init; } = new();
    /// <summary>The task whose tick waits for Undo.</summary>
    public string? Held { get; init; }
    /// <summary>Items logged today.</summary>
    public int Items { get; init; }
    /// <summary>Local clock time of the first activity, such as "09:41".</summary>
    public string? StartedAt { get; init; }
    /// <summary>Local clock time of today's seal.</summary>
    public string? SealedAt { get; init; }
    /// <summary>Local clock time capture resumes, when paused until a time.</summary>
    public string? PausedUntil { get; init; }
    public DayStory.Behind? Behind { get; init; }
    public bool ReminderPassed { get; init; }
    public string? Issue { get; init; }
    public bool ShowsTempo { get; init; } = true;

    public PanelInput() { }
}

/// <summary>
/// The one action the day needs. Matches macOS Cadence Panel.PanelAction.
/// </summary>
public enum PanelAction
{
    FinishSetup,
    PlanDay,
    PlanToday,
    WrapUp,
    SealAsEmpty,
    LastWeekRecap,
    Fix,
}

public static class PanelActionTitles
{
    public static string Title(PanelAction action) => action switch
    {
        PanelAction.FinishSetup => "Finish setting up",
        PanelAction.PlanDay => "Plan your day",
        PanelAction.PlanToday => "Plan today",
        PanelAction.WrapUp => "Wrap up",
        PanelAction.SealAsEmpty => "Seal as empty",
        PanelAction.LastWeekRecap => "See last week's recap",
        PanelAction.Fix => "Open Cadence to fix",
        _ => string.Empty,
    };

    public static string Title(PanelAction action, int open) => action switch
    {
        PanelAction.WrapUp => open > 0 ? $"Wrap up, {open} open" : "Wrap up",
        _ => Title(action),
    };
}

/// <summary>
/// The panel's action table: which action to show for each day state.
/// Matches macOS Cadence Panel.PanelAction.choose.
/// </summary>
public static class PanelActionChooser
{
    /// <summary>States where a passed reminder still offers Wrap up.</summary>
    private static readonly DayStory.DayState[] CanWrap =
    {
        DayStory.DayState.Learning, DayStory.DayState.FirstSync, DayStory.DayState.SourceBehind,
        DayStory.DayState.OnCall, DayStory.DayState.YesterdayOpen, DayStory.DayState.ClosedUnsealed,
    };

    public static PanelAction? Choose(DayStory.DayState? state, int planned, int open, bool reminderPassed)
    {
        if (state == null)
            return null;

        // A passed reminder offers Wrap up whatever outranked wrap-up due.
        if (reminderPassed && planned > 0 && CanWrap.Contains(state.Value))
            return PanelAction.WrapUp;

        return state.Value switch
        {
            DayStory.DayState.StoreProblem => PanelAction.Fix,
            DayStory.DayState.FirstRun => PanelAction.FinishSetup,
            DayStory.DayState.Sealed or DayStory.DayState.EditedAfterWrapUp => PanelAction.LastWeekRecap,
            DayStory.DayState.Paused or DayStory.DayState.Leave or DayStory.DayState.Sick
                or DayStory.DayState.Holiday or DayStory.DayState.Weekend => null,
            DayStory.DayState.WrapUpDue or DayStory.DayState.PlanSettled => PanelAction.WrapUp,
            DayStory.DayState.NothingLogged => PanelAction.SealAsEmpty,
            DayStory.DayState.YesterdayOpen => planned == 0 ? PanelAction.PlanToday : null,
            _ => planned == 0 ? PanelAction.PlanDay : null,
        };
    }
}

/// <summary>
/// The panel as data: what the header says, which note shows, what the plan area
/// holds, the count, the log field and the one action. Pure — every panel state
/// can be unit-tested without WPF.
/// Matches macOS Cadence Panel.PanelContent.
/// </summary>
public sealed class PanelContent
{
    /// <summary>Up to this many plan rows, then "N more in Today".</summary>
    public const int Rows = 6;

    /// <summary>One plan row.</summary>
    public sealed record Row(string Id, string Title, TaskStatus Status, bool Tickable, bool Held);

    /// <summary>One note line with an action button.</summary>
    public sealed record PanelNote(string Text, NoteButton Button);

    /// <summary>One note button.</summary>
    public enum NoteButton
    {
        Resume,
        Sources,
        OpenCadence,
    }

    /// <summary>Done/planned count for the header.</summary>
    public sealed record Count(int Done, int Planned, bool Held)
    {
        public string Text => Held ? $"Logged, {Done} of {Planned}" : $"{Done} of {Planned}";
    }

    /// <summary>The plan area variant.</summary>
    public enum AreaType
    {
        Plan,
        Carried,
        Enjoy,
        NoPlan,
        None,
    }

    public DayStory.DayState? State { get; init; }
    public string Headline { get; init; } = string.Empty;
    public string Line { get; init; } = string.Empty;
    public PanelNote? Note { get; init; }
    public AreaType Area { get; init; }
    /// <summary>Plan rows (first 6), oldest → newest.</summary>
    public List<Row> PlanRows { get; init; } = new();
    /// <summary>How many more plan rows beyond the first 6.</summary>
    public int PlanMore { get; init; }
    /// <summary>Plan count.</summary>
    public Count PlanCount { get; init; } = new(0, 0, false);
    /// <summary>Whether the plan is sealed (read-only).</summary>
    public bool PlanSealed { get; init; }
    /// <summary>Carried rows.</summary>
    public List<Row> CarriedRows { get; init; } = new();
    public bool LogEnabled { get; init; }
    public PanelAction? Action { get; init; }
    public bool ShowsDayOff { get; init; }
    public bool ShowsTempo { get; init; } = true;

    /// <summary>
    /// Builds the panel content from a <see cref="PanelInput"/>. Pure: no WPF,
    /// no store, no clock — just input → output.
    /// </summary>
    public static PanelContent FromInput(PanelInput input)
    {
        var state = input.Story?.State;
        var problem = state == DayStory.DayState.StoreProblem;
        var sealedState = state == DayStory.DayState.Sealed || state == DayStory.DayState.EditedAfterWrapUp;
        var off = IsOff(state);

        var shown = input.Plan.Select(task =>
            input.Held == task.Id ? TaskStatus.Done : TaskStatusExtensions.FromPlanTaskStatus(task.Status))
            .ToList();
        var open = shown.Count(s => s == TaskStatus.Open);

        // Compute area-specific data first (all properties are init-only).
        AreaType area;
        var planRows = new List<Row>();
        var planMore = 0;
        var planCount = new Count(0, 0, false);
        var planSealed = false;
        var carriedRows = new List<Row>();

        if (problem)
        {
            area = AreaType.None;
        }
        else if (input.Plan.Count > 0)
        {
            area = AreaType.Plan;
            planRows = input.Plan
                .Take(Rows)
                .Select((task, index) =>
                {
                    var status = shown[index];
                    return new Row(
                        Id: task.Id,
                        Title: task.Description,
                        Status: status,
                        Tickable: !sealedState && status == TaskStatus.Open,
                        Held: input.Held == task.Id);
                })
                .ToList();
            planCount = new Count(
                Done: shown.Count(s => s == TaskStatus.Done),
                Planned: input.Plan.Count,
                Held: input.Held != null);
            planMore = Math.Max(0, input.Plan.Count - Rows);
            planSealed = sealedState;
        }
        else if (off)
        {
            area = AreaType.Enjoy;
        }
        else if (input.Carried.Count > 0)
        {
            area = AreaType.Carried;
            carriedRows = input.Carried
                .Take(Rows)
                .Select(task => new Row(
                    Id: task.Id,
                    Title: task.Description,
                    Status: TaskStatus.Open,
                    Tickable: false,
                    Held: false))
                .ToList();
        }
        else
        {
            area = AreaType.NoPlan;
        }

        return new PanelContent
        {
            State = state,
            Headline = input.Story?.Headline ?? string.Empty,
            Line = ComputeLine(input),
            Note = ComputeNote(input),
            LogEnabled = !problem,
            Action = PanelActionChooser.Choose(state, input.Plan.Count, open, input.ReminderPassed),
            ShowsDayOff = state != null && !off && !sealedState && !problem,
            ShowsTempo = input.ShowsTempo,
            Area = area,
            PlanRows = planRows,
            PlanMore = planMore,
            PlanCount = planCount,
            PlanSealed = planSealed,
            CarriedRows = carriedRows,
        };
    }

    /// <summary>Whether Day off should show in the footer (not off, not sealed, not problem).</summary>
    public static bool ShouldShowDayOff(DayStory.DayState? state) =>
        state != null && !IsOff(state) && state != DayStory.DayState.Sealed && state != DayStory.DayState.EditedAfterWrapUp;

    /// <summary>Leave, sick, holiday and the weekend: nothing is expected.</summary>
    public static bool IsOff(DayStory.DayState? state) => state switch
    {
        DayStory.DayState.Leave => true,
        DayStory.DayState.Sick => true,
        DayStory.DayState.Holiday => true,
        DayStory.DayState.Weekend => true,
        _ => false,
    };

    /// <summary>The header's one short line.</summary>
    private static string ComputeLine(PanelInput input)
    {
        var items = CountNoun(input.Items, "item");
        switch (input.Story?.State)
        {
            case DayStory.DayState.StoreProblem:
                return "Nothing can be saved until this is fixed.";
            case var s when IsOff(s):
                return "Nothing expected today.";
            case DayStory.DayState.Sealed or DayStory.DayState.EditedAfterWrapUp:
                return $"Sealed at {input.SealedAt ?? "-"}, {items} logged.";
            default:
                if (input.StartedAt != null)
                    return $"{items} logged since {input.StartedAt}.";
                return DateLine(input.Date) + ".";
        }
    }

    /// <summary>The date in the system locale, such as "Thursday 29 Oct.".  </summary>
    private static string DateLine(string dateStr)
    {
        if (!DateTime.TryParse(dateStr, out var date))
            return dateStr;
        var dayOfWeek = date.DayOfWeek switch
        {
            DayOfWeek.Monday => "Monday",
            DayOfWeek.Tuesday => "Tuesday",
            DayOfWeek.Wednesday => "Wednesday",
            DayOfWeek.Thursday => "Thursday",
            DayOfWeek.Friday => "Friday",
            DayOfWeek.Saturday => "Saturday",
            DayOfWeek.Sunday => "Sunday",
            _ => dateStr,
        };
        return $"{dayOfWeek} {date:dd MMM}";
    }

    /// <summary>The note line, if any.</summary>
    public static PanelNote? ComputeNote(PanelInput input)
    {
        if (input.Issue != null)
        {
            var words = input.Issue.EndsWith(".") ? input.Issue[..^1] : input.Issue;
            var lowered = char.ToLowerInvariant(words[0]) + words[1..];
            return new PanelNote($"Not saved: {lowered}.", NoteButton.OpenCadence);
        }

        return input.Story?.State switch
        {
            DayStory.DayState.Paused =>
                new PanelNote(input.PausedUntil != null
                    ? $"Capture paused until {input.PausedUntil}."
                    : "Capture paused.", NoteButton.Resume),
            DayStory.DayState.SourceBehind =>
                input.Behind != null
                    ? new PanelNote($"{input.Behind.Source} last synced at {input.Behind.LastSync}.", NoteButton.Sources)
                    : null,
            _ => null,
        };
    }

    private static string CountNoun(int n, string noun) => $"{n} {noun}{(n == 1 ? "" : "s")}";
}