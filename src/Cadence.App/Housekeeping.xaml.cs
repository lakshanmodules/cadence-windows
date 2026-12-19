using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Housekeeping — scheduled collector timer UI.
/// Matches macOS CadenceUI/Housekeeping/Housekeeping.swift.
/// </summary>
public partial class Housekeeping : UserControl
{
    public Housekeeping()
    {
        InitializeComponent();
    }
}
