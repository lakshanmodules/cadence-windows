using System.Windows.Controls;

namespace Cadence.App.Panel;

/// <summary>
/// WPF view for PanelSpecimens — panel variant specimens (sealed, open, paused, day-off, first-run).
/// Matches macOS Cadence PanelSpecimens component.
/// </summary>
public partial class PanelSpecimens : System.Windows.Controls.UserControl
{
    public PanelSpecimens()
    {
        InitializeComponent();
    }
}
