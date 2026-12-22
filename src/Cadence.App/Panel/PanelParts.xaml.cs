using System.Windows.Controls;

namespace Cadence.App.Panel;

/// <summary>
/// WPF view for PanelParts — reusable panel sub-components (mark, tick, undo, action).
/// Matches macOS Cadence PanelParts component.
/// </summary>
public partial class PanelParts : System.Windows.Controls.UserControl
{
    public PanelParts()
    {
        InitializeComponent();
    }
}
