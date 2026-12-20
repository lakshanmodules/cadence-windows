using System;

namespace Cadence.Core.Day;

/// <summary>
/// What the panel and the status item's menu hand to the rest of the app:
/// ticks, logging, days off, working after all and resume go straight through
/// the store/app; everything that opens another surface goes through closures,
/// so the window, the sheets and the capture bar are wired by whoever builds them.
/// Matches macOS Cadence Panel.PanelActions.
/// </summary>
public sealed class PanelActions
{
    /// <summary>A section of the window.</summary>
    public enum Section
    {
        Today,
        Insights,
    }

    /// <summary>A pane of Settings.</summary>
    public enum Pane
    {
        General,
        Sources,
    }

    /// <summary>Opens the window on a section, bringing the app forward.</summary>
    public Action<Section> OpenWindow { get; init; } = _ => { };

    /// <summary>The morning plan sheet.</summary>
    public Action OpenPlanSheet { get; init; } = () => { };

    /// <summary>The wrap-up sheet.</summary>
    public Action OpenWrapUp { get; init; } = () => { };

    /// <summary>Last week's recap.</summary>
    public Action OpenRecap { get; init; } = () => { };

    /// <summary>Opens a Settings pane.</summary>
    public Action<Pane> OpenSettings { get; init; } = _ => { };

    /// <summary>Seals today with nothing logged.</summary>
    public Action SealAsEmpty { get; init; } = () => { };

    /// <summary>The capture bar.</summary>
    public Action OpenCapture { get; init; } = () => { };

    public PanelActions() { }

    /// <summary>Runs the panel's one action.</summary>
    public void Run(PanelAction action)
    {
        switch (action)
        {
            case PanelAction.Fix or PanelAction.FinishSetup:
                OpenWindow(Section.Today);
                break;
            case PanelAction.PlanDay or PanelAction.PlanToday:
                OpenPlanSheet();
                break;
            case PanelAction.WrapUp:
                OpenWrapUp();
                break;
            case PanelAction.SealAsEmpty:
                SealAsEmpty();
                break;
            case PanelAction.LastWeekRecap:
                OpenRecap();
                break;
        }
    }
}