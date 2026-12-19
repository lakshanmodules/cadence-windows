using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// First-run step — workday selection.
/// Matches macOS CadenceUI/FirstRun/FirstRunView.swift step flow.
/// </summary>
public partial class FirstRunStepWorkdays : UserControl
{
    public FirstRunStepWorkdays()
    {
        InitializeComponent();
    }
}
