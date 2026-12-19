using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// First-run step — timezone selection.
/// Matches macOS CadenceUI/FirstRun/FirstRunView.swift step flow.
/// </summary>
public partial class FirstRunStepTimezone : UserControl
{
    public FirstRunStepTimezone()
    {
        InitializeComponent();
    }
}
