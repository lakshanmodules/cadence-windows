using System.Collections.Generic;
using System.Windows.Controls;

namespace Cadence.App.Panel;

/// <summary>
/// WPF view for PanelContent — main panel content showing the task list (six-task cap).
/// Matches macOS Cadence PanelContent component.
/// </summary>
public partial class PanelContent : System.Windows.Controls.UserControl
{
    public PanelContent()
    {
        InitializeComponent();
        // Six-task cap placeholder
        TaskList.ItemsSource = new List<string>
        {
            "Task 1",
            "Task 2",
            "Task 3",
            "Task 4",
            "Task 5",
            "Task 6"
        };
    }
}
