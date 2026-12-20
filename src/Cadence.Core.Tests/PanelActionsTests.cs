using System;
using Cadence.Core.Day;
using Xunit;

namespace Cadence.Core.Tests;

public class PanelActionsTests
{
    [Fact]
    public void Run_FixOpensTodayWindow()
    {
        PanelActions.Section? opened = null;
        var actions = new PanelActions
        {
            OpenWindow = s => opened = s,
        };
        actions.Run(PanelAction.Fix);
        Assert.Equal(PanelActions.Section.Today, opened);
    }

    [Fact]
    public void Run_FinishSetupOpensTodayWindow()
    {
        PanelActions.Section? opened = null;
        var actions = new PanelActions
        {
            OpenWindow = s => opened = s,
        };
        actions.Run(PanelAction.FinishSetup);
        Assert.Equal(PanelActions.Section.Today, opened);
    }

    [Fact]
    public void Run_PlanDayOpensPlanSheet()
    {
        var opened = false;
        var actions = new PanelActions { OpenPlanSheet = () => opened = true };
        actions.Run(PanelAction.PlanDay);
        Assert.True(opened);
    }

    [Fact]
    public void Run_PlanTodayOpensPlanSheet()
    {
        var opened = false;
        var actions = new PanelActions { OpenPlanSheet = () => opened = true };
        actions.Run(PanelAction.PlanToday);
        Assert.True(opened);
    }

    [Fact]
    public void Run_WrapUpOpensWrapUpSheet()
    {
        var opened = false;
        var actions = new PanelActions { OpenWrapUp = () => opened = true };
        actions.Run(PanelAction.WrapUp);
        Assert.True(opened);
    }

    [Fact]
    public void Run_SealAsEmptyCallsSeal()
    {
        var called = false;
        var actions = new PanelActions { SealAsEmpty = () => called = true };
        actions.Run(PanelAction.SealAsEmpty);
        Assert.True(called);
    }

    [Fact]
    public void Run_LastWeekRecapOpensRecap()
    {
        var opened = false;
        var actions = new PanelActions { OpenRecap = () => opened = true };
        actions.Run(PanelAction.LastWeekRecap);
        Assert.True(opened);
    }

    [Fact]
    public void Defaults_AreNoOps()
    {
        var actions = new PanelActions();
        // Should not throw even though all callbacks are no-ops.
        actions.Run(PanelAction.Fix);
        actions.Run(PanelAction.PlanDay);
        actions.Run(PanelAction.WrapUp);
        actions.Run(PanelAction.SealAsEmpty);
        actions.Run(PanelAction.LastWeekRecap);
        actions.Run(PanelAction.FinishSetup);
        actions.Run(PanelAction.PlanToday);
    }
}