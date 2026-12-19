using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Day browser — stepped day navigation.
/// Matches macOS CadenceUI/Window/Today/DayBrowser.swift.
/// </summary>
public partial class DayBrowser : UserControl
{
    public DayBrowser()
    {
        InitializeComponent();
    }
}
