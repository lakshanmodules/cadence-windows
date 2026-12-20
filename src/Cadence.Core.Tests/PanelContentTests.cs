using System;
using System.Collections.Generic;
using Cadence.Core.Day;
using Cadence.Core.Model;
using DayTaskStatus = Cadence.Core.Day.TaskStatus;
using Xunit;

namespace Cadence.Core.Tests;

public class PanelContentTests
{
    private static PlanTask Task(string id, string description, string status = "open") => new()
    {
        Id = id,
        Day = "2026-10-29",
        Description = description,
        Status = status,
    };

    // Builds a DayStory.Input whose StateOf() produces the given state.
    private static DayStory.Input InputFor(DayStory.DayState state, int planned = 0, int resolved = 0,
        int items = 0, string? sealedAt = null, bool reminderPassed = false, bool storeProblem = false,
        bool paused = false, bool firstRun = false, DayStory.DayOff? dayOff = null,
        DayStory.Previous? previous = null, string? wrapUpReminder = null, DayStory.Behind? behind = null,
        bool onCall = false, int countedWorkdays = 10, int lateAdditions = 0, int aiSessions = 0,
        (int Low, int High)? usualByNow = null, int carried = 0)
    {
        return new DayStory.Input
        {
            Date = "2026-10-29",
            StoreProblem = storeProblem,
            Paused = paused,
            SealedAt = sealedAt,
            LateAdditions = lateAdditions,
            Previous = previous,
            DayOff = dayOff,
            FirstRun = firstRun,
            WrapUpReminder = wrapUpReminder,
            Behind = behind,
            OnCall = onCall,
            CountedWorkdays = countedWorkdays,
            AISessions = aiSessions,
            UsualByNow = usualByNow,
            Planned = planned,
            Resolved = resolved,
            Items = items,
            Carried = carried,
        };
    }

    private static PanelInput PanelInput(DayStory? story = null, List<PlanTask>? plan = null,
        List<PlanTask>? carried = null, string? held = null, int items = 0, string? startedAt = null,
        string? sealedAt = null, string? pausedUntil = null, DayStory.Behind? behind = null,
        bool reminderPassed = false, string? issue = null, bool showsTempo = true,
        string date = "2026-10-29") => new()
    {
        Story = story,
        Date = date,
        Plan = plan ?? new(),
        Carried = carried ?? new(),
        Held = held,
        Items = items,
        StartedAt = startedAt,
        SealedAt = sealedAt,
        PausedUntil = pausedUntil,
        Behind = behind,
        ReminderPassed = reminderPassed,
        Issue = issue,
        ShowsTempo = showsTempo,
    };

    // ---- PanelActionChooser.Choose ----

    [Theory]
    [InlineData(DayStory.DayState.StoreProblem, 0, 0, false, PanelAction.Fix)]
    [InlineData(DayStory.DayState.FirstRun, 0, 0, false, PanelAction.FinishSetup)]
    [InlineData(DayStory.DayState.Sealed, 5, 5, false, PanelAction.LastWeekRecap)]
    [InlineData(DayStory.DayState.EditedAfterWrapUp, 5, 5, false, PanelAction.LastWeekRecap)]
    [InlineData(DayStory.DayState.Paused, 0, 0, false, null)]
    [InlineData(DayStory.DayState.Leave, 0, 0, false, null)]
    [InlineData(DayStory.DayState.Sick, 0, 0, false, null)]
    [InlineData(DayStory.DayState.Holiday, 0, 0, false, null)]
    [InlineData(DayStory.DayState.Weekend, 0, 0, false, null)]
    [InlineData(DayStory.DayState.WrapUpDue, 5, 3, false, PanelAction.WrapUp)]
    [InlineData(DayStory.DayState.PlanSettled, 5, 5, false, PanelAction.WrapUp)]
    [InlineData(DayStory.DayState.NothingLogged, 0, 0, false, PanelAction.SealAsEmpty)]
    [InlineData(DayStory.DayState.YesterdayOpen, 0, 0, false, PanelAction.PlanToday)]
    [InlineData(DayStory.DayState.YesterdayOpen, 3, 1, false, null)]
    [InlineData(DayStory.DayState.Morning, 0, 0, false, PanelAction.PlanDay)]
    [InlineData(DayStory.DayState.Planned, 3, 0, false, null)]
    [InlineData(DayStory.DayState.InRhythm, 5, 3, false, null)]
    public void Choose_MapsStateToAction(DayStory.DayState state, int planned, int open,
        bool reminderPassed, PanelAction? expected)
    {
        var result = PanelActionChooser.Choose(state, planned, open, reminderPassed);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Choose_ReminderPassedOffersWrapUp()
    {
        var result = PanelActionChooser.Choose(DayStory.DayState.WrapUpDue, 5, 3, true);
        Assert.Equal(PanelAction.WrapUp, result);

        var noWrap = PanelActionChooser.Choose(DayStory.DayState.InRhythm, 5, 3, true);
        Assert.Null(noWrap);
    }

    [Fact]
    public void Choose_NullStateReturnsNull()
    {
        Assert.Null(PanelActionChooser.Choose(null, 0, 0, false));
    }

    [Fact]
    public void ChooseTitles_AreStable()
    {
        Assert.Equal("Finish setting up", PanelActionTitles.Title(PanelAction.FinishSetup));
        Assert.Equal("Plan your day", PanelActionTitles.Title(PanelAction.PlanDay));
        Assert.Equal("Plan today", PanelActionTitles.Title(PanelAction.PlanToday));
        Assert.Equal("Wrap up, 2 open", PanelActionTitles.Title(PanelAction.WrapUp, 2));
        Assert.Equal("Wrap up", PanelActionTitles.Title(PanelAction.WrapUp, 0));
        Assert.Equal("Seal as empty", PanelActionTitles.Title(PanelAction.SealAsEmpty));
        Assert.Equal("See last week's recap", PanelActionTitles.Title(PanelAction.LastWeekRecap));
        Assert.Equal("Open Cadence to fix", PanelActionTitles.Title(PanelAction.Fix));
    }

    // ---- PanelContent.FromInput ----

    [Fact]
    public void FromInput_StoreProblem_YieldsNoneArea()
    {
        var story = new DayStory(InputFor(DayStory.DayState.StoreProblem, storeProblem: true));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.Equal(PanelContent.AreaType.None, content.Area);
        Assert.False(content.LogEnabled);
        Assert.Equal("Nothing can be saved until this is fixed.", content.Line);
        Assert.Equal(PanelAction.Fix, content.Action);
    }

    [Fact]
    public void FromInput_Sealed_YieldsPlanArea_Sealed()
    {
        var plan = new List<PlanTask> { Task("t1", "Task one", "done"), Task("t2", "Task two", "open") };
        var story = new DayStory(InputFor(DayStory.DayState.Sealed, sealedAt: "18:12", planned: 2, resolved: 2, items: 8));
        var content = PanelContent.FromInput(PanelInput(story: story, plan: plan, items: 8, sealedAt: "18:12"));

        Assert.Equal(PanelContent.AreaType.Plan, content.Area);
        Assert.True(content.PlanSealed);
        Assert.Equal(2, content.PlanRows.Count);
        Assert.Equal("Task one", content.PlanRows[0].Title);
        Assert.Equal(DayTaskStatus.Done, content.PlanRows[0].Status);
        Assert.False(content.PlanRows[0].Tickable); // sealed → not tickable
        Assert.Equal("1 of 2", content.PlanCount.Text);
        Assert.Equal("Sealed at 18:12, 8 items logged.", content.Line);
        Assert.Equal(PanelAction.LastWeekRecap, content.Action);
        Assert.False(content.ShowsDayOff);
    }

    [Fact]
    public void FromInput_FirstRun_YieldsNoPlan_FinishSetup()
    {
        var story = new DayStory(InputFor(DayStory.DayState.FirstRun, firstRun: true, countedWorkdays: 0));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.Equal(PanelContent.AreaType.NoPlan, content.Area);
        Assert.Equal(PanelAction.FinishSetup, content.Action);
    }

    [Fact]
    public void FromInput_Morning_NoPlan_PlanDay()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Morning, planned: 0, resolved: 0, items: 0, carried: 3));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.Equal(PanelContent.AreaType.NoPlan, content.Area);
        Assert.Equal(PanelAction.PlanDay, content.Action);
    }

    [Fact]
    public void FromInput_Planned_HasPlanRows_PlanDay()
    {
        var plan = new List<PlanTask>
        {
            Task("t1", "Task one", "open"),
            Task("t2", "Task two", "open"),
            Task("t3", "Task three", "done"),
        };
        var story = new DayStory(InputFor(DayStory.DayState.Planned, planned: 3, resolved: 1, items: 1));
        var content = PanelContent.FromInput(PanelInput(story: story, plan: plan));

        Assert.Equal(PanelContent.AreaType.Plan, content.Area);
        Assert.Equal(3, content.PlanRows.Count);
        Assert.False(content.PlanSealed);
        Assert.True(content.PlanRows[0].Tickable);
        Assert.False(content.PlanRows[2].Tickable); // done → not tickable
        Assert.Equal("1 of 3", content.PlanCount.Text);
        Assert.Null(content.Action); // planned > 0 means nil action
    }

    [Fact]
    public void FromInput_HeldTask_NotTickable_DoneStatus()
    {
        var plan = new List<PlanTask> { Task("t1", "Held task", "open") };
        var story = new DayStory(InputFor(DayStory.DayState.InRhythm, planned: 1, resolved: 0, items: 1));
        var content = PanelContent.FromInput(PanelInput(story: story, plan: plan, held: "t1"));

        Assert.Single(content.PlanRows);
        Assert.Equal("t1", content.PlanRows[0].Id);
        Assert.Equal(DayTaskStatus.Done, content.PlanRows[0].Status); // held reads as done
        Assert.True(content.PlanRows[0].Held);
        Assert.False(content.PlanRows[0].Tickable);
        Assert.True(content.PlanCount.Held);
    }

    [Fact]
    public void FromInput_MoreThanSixRows_ShowsPlanMore()
    {
        var plan = new List<PlanTask>();
        for (var i = 0; i < 8; i++)
            plan.Add(Task($"t{i}", $"Task {i}", "open"));
        var story = new DayStory(InputFor(DayStory.DayState.Planned, planned: 8, resolved: 0, items: 0));
        var content = PanelContent.FromInput(PanelInput(story: story, plan: plan));

        Assert.Equal(6, content.PlanRows.Count);
        Assert.Equal(2, content.PlanMore);
    }

    [Fact]
    public void FromInput_Carried_YieldsCarriedArea()
    {
        var carried = new List<PlanTask> { Task("c1", "Carried one"), Task("c2", "Carried two") };
        var story = new DayStory(InputFor(DayStory.DayState.Morning, planned: 0, resolved: 0, items: 0, carried: 2));
        var content = PanelContent.FromInput(PanelInput(story: story, carried: carried));

        Assert.Equal(PanelContent.AreaType.Carried, content.Area);
        Assert.Equal(2, content.CarriedRows.Count);
        Assert.All(content.CarriedRows, r => Assert.False(r.Tickable));
        Assert.Equal(PanelAction.PlanDay, content.Action);
    }

    [Fact]
    public void FromInput_DayOff_YieldsEnjoyArea()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Leave, dayOff: DayStory.DayOff.Leave));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.Equal(PanelContent.AreaType.Enjoy, content.Area);
        Assert.Null(content.Action);
    }

    [Fact]
    public void FromInput_Issue_YieldsIssueNote_OpenCadence()
    {
        var story = new DayStory(InputFor(DayStory.DayState.InRhythm));
        var content = PanelContent.FromInput(PanelInput(story: story, issue: "Write failed."));

        Assert.NotNull(content.Note);
        Assert.Equal("Not saved: write failed.", content.Note.Text);
        Assert.Equal(PanelContent.NoteButton.OpenCadence, content.Note.Button);
    }

    [Fact]
    public void FromInput_Paused_YieldsPauseNote_Resume()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Paused, paused: true, planned: 5, resolved: 2, items: 7));
        var content = PanelContent.FromInput(PanelInput(story: story, pausedUntil: "15:00"));

        Assert.NotNull(content.Note);
        Assert.Equal("Capture paused until 15:00.", content.Note.Text);
        Assert.Equal(PanelContent.NoteButton.Resume, content.Note.Button);
    }

    [Fact]
    public void FromInput_Paused_NoUntil_YieldsPauseNote()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Paused, paused: true));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.Equal("Capture paused.", content.Note.Text);
    }

    [Fact]
    public void FromInput_SourceBehind_YieldsSourceNote_Sources()
    {
        var story = new DayStory(InputFor(DayStory.DayState.SourceBehind,
            behind: new DayStory.Behind { Source = "GitHub", LastSync = "13:40" }));
        var content = PanelContent.FromInput(PanelInput(story: story,
            behind: new DayStory.Behind { Source = "GitHub", LastSync = "13:40" }));

        Assert.NotNull(content.Note);
        Assert.Equal("GitHub last synced at 13:40.", content.Note.Text);
        Assert.Equal(PanelContent.NoteButton.Sources, content.Note.Button);
    }

    [Fact]
    public void FromInput_StartedAt_YieldsSinceLine()
    {
        var story = new DayStory(InputFor(DayStory.DayState.InRhythm, planned: 5, resolved: 2, items: 8));
        var content = PanelContent.FromInput(PanelInput(story: story, startedAt: "09:41", items: 8));

        Assert.Equal("8 items logged since 09:41.", content.Line);
    }

    [Fact]
    public void FromInput_NoStartedAt_YieldsDateLine()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Planned, planned: 3, resolved: 0, items: 0));
        var content = PanelContent.FromInput(PanelInput(story: story, date: "2026-10-29"));

        Assert.Equal("Thursday 29 Oct.", content.Line);
    }

    [Fact]
    public void FromInput_ShowsDayOff_WhenNotOffNotSealedNotProblem()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Morning, planned: 0, resolved: 0, items: 0));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.True(content.ShowsDayOff);
    }

    [Fact]
    public void FromInput_HidesDayOff_WhenOff()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Leave, dayOff: DayStory.DayOff.Leave));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.False(content.ShowsDayOff);
    }

    [Fact]
    public void FromInput_HidesDayOff_WhenSealed()
    {
        var story = new DayStory(InputFor(DayStory.DayState.Sealed, sealedAt: "18:12", planned: 5, resolved: 5));
        var content = PanelContent.FromInput(PanelInput(story: story));

        Assert.False(content.ShowsDayOff);
    }

    // ---- DayTaskStatus extensions ----

    [Theory]
    [InlineData("done", DayTaskStatus.Done)]
    [InlineData("slipped", DayTaskStatus.Slipped)]
    [InlineData("dropped", DayTaskStatus.Dropped)]
    [InlineData("moved", DayTaskStatus.Moved)]
    [InlineData("open", DayTaskStatus.Open)]
    [InlineData(null, DayTaskStatus.Open)]
    [InlineData("", DayTaskStatus.Open)]
    [InlineData("unknown", DayTaskStatus.Open)]
    public void FromPlanTaskStatus_MapsStringToEnum(string? status, DayTaskStatus expected)
    {
        Assert.Equal(expected, TaskStatusExtensions.FromPlanTaskStatus(status));
    }

    [Theory]
    [InlineData(DayTaskStatus.Done, "done")]
    [InlineData(DayTaskStatus.Slipped, "slipped")]
    [InlineData(DayTaskStatus.Dropped, "dropped")]
    [InlineData(DayTaskStatus.Moved, "moved")]
    [InlineData(DayTaskStatus.Open, "open")]
    public void ToPlanTaskStatus_MapsEnumToString(DayTaskStatus status, string expected)
    {
        Assert.Equal(expected, status.ToPlanTaskStatus());
    }
}