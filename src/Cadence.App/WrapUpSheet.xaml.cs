using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Wrap-up sheet — wrap-up reminders overlay.
/// Matches macOS CadenceUI/Sheets/WrapUpSheet.swift.
/// </summary>
public partial class WrapUpSheet : UserControl
{
    public WrapUpSheet()
    {
        InitializeComponent();
    }
}
