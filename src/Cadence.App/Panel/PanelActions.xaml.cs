using System.Windows.Controls;

namespace Cadence.App.Panel;

/// <summary>
/// WPF view for PanelActions — action buttons (plan, seal, reopen, edit) in the panel.
/// Matches macOS Cadence PanelActions component.
/// </summary>
public partial class PanelActions : System.Windows.Controls.UserControl
{
    public PanelActions()
    {
        InitializeComponent();
    }
}
