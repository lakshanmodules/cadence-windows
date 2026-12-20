using Cadence.Core.Day;
using Cadence.Core.Panel;
using Xunit;

namespace Cadence.Core.Tests;

public class StatusMenuModelTests
{
    [Fact]
    public void MenuHasSevenEntries()
    {
        var model = new StatusMenuModel(DayStory.DayState.InRhythm, false);
        Assert.Equal(7, model.Items.Count);
    }

    [Fact]
    public void MenuHidesDayOffOnSealedDays()
    {
        var model = new StatusMenuModel(DayStory.DayState.Sealed, false);
        Assert.DoesNotContain(model.Items, i => i.Id == "dayoff");
    }

    [Fact]
    public void MenuHidesDayOffOnDaysOff()
    {
        var model = new StatusMenuModel(DayStory.DayState.Leave, false);
        Assert.DoesNotContain(model.Items, i => i.Id == "dayoff");
    }

    [Fact]
    public void MenuHidesDayOffOnStoreProblem()
    {
        var model = new StatusMenuModel(DayStory.DayState.StoreProblem, false);
        Assert.DoesNotContain(model.Items, i => i.Id == "dayoff");
    }

    [Fact]
    public void MenuShowsDayOffOnNormalDays()
    {
        var model = new StatusMenuModel(DayStory.DayState.InRhythm, false);
        Assert.Contains(model.Items, i => i.Id == "dayoff");
    }

    [Fact]
    public void MenuShowsPauseOrResume()
    {
        var paused = new StatusMenuModel(DayStory.DayState.InRhythm, true);
        Assert.Contains(paused.Items, i => i.Id == "resume");

        var notPaused = new StatusMenuModel(DayStory.DayState.InRhythm, false);
        Assert.Contains(notPaused.Items, i => i.Id == "pause");
    }

    [Fact]
    public void DayOffSubmenuHasFourEntries()
    {
        var submenu = StatusMenuModel.DayOffSubmenu();
        Assert.Equal(4, submenu.Count);
        Assert.Contains(submenu, i => i.Id == "leave");
        Assert.Contains(submenu, i => i.Id == "sick");
        Assert.Contains(submenu, i => i.Id == "holiday");
        Assert.Contains(submenu, i => i.Id == "weekend");
    }
}