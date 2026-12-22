using System.Windows.Controls;

namespace Cadence.App.Panel;

/// <summary>
/// WPF view for StatusMenuModel — tray menu model (Open, Insights, Recap, Day-off, Pause, Settings, Exit).
/// Matches macOS Cadence StatusMenuModel component.
/// </summary>
public partial class StatusMenuModel : System.Windows.Controls.UserControl
{
    public StatusMenuModel()
    {
        InitializeComponent();
    }
}
