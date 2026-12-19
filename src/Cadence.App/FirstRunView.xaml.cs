using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// First-run setup wizard — step 1 welcome.
/// Matches macOS CadenceUI/FirstRun/FirstRunView.swift.
/// </summary>
public partial class FirstRunView : UserControl
{
    public FirstRunView()
    {
        InitializeComponent();
    }
}
