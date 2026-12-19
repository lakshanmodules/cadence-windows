using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Log section — one day's log entries.
/// Matches macOS CadenceUI/Window/LogSection.swift.
/// </summary>
public partial class LogSection : UserControl
{
    public LogSection()
    {
        InitializeComponent();
    }
}
