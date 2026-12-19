using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Sealing view — day seal overlay.
/// Matches macOS CadenceUI/Sheets/SealingView.swift.
/// </summary>
public partial class SealingView : UserControl
{
    public SealingView()
    {
        InitializeComponent();
    }
}
