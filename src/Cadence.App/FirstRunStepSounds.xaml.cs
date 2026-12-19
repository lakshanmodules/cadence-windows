using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// First-run step — sound cue level.
/// Matches macOS CadenceUI/FirstRun/FirstRunView.swift step flow.
/// </summary>
public partial class FirstRunStepSounds : UserControl
{
    public FirstRunStepSounds()
    {
        InitializeComponent();
    }
}
