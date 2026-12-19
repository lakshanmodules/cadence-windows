using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// First-run step — wrap-up reminder time.
/// Matches macOS CadenceUI/FirstRun/FirstRunView.swift step flow.
/// </summary>
public partial class FirstRunStepReminders : UserControl
{
    public FirstRunStepReminders()
    {
        InitializeComponent();
    }
}
