using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// First-run step — collector connections.
/// Matches macOS CadenceUI/FirstRun/FirstRunView.swift step flow.
/// </summary>
public partial class FirstRunStepCollectors : UserControl
{
    public FirstRunStepCollectors()
    {
        InitializeComponent();
    }
}
