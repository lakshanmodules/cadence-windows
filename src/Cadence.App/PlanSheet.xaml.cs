using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Plan sheet — plan task ticking overlay.
/// Matches macOS CadenceUI/Sheets/PlanSheet.swift.
/// </summary>
public partial class PlanSheet : UserControl
{
    public PlanSheet()
    {
        InitializeComponent();
    }
}
