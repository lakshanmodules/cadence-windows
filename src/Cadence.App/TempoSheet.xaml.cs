using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Tempo sheet — tempo character sheet.
/// Matches macOS CadenceUI/Tempo/TempoSheet.swift.
/// </summary>
public partial class TempoSheet : UserControl
{
    public TempoSheet()
    {
        InitializeComponent();
    }
}
