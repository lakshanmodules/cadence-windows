using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Settings sheets — source and restore sheet overlays.
/// Matches macOS CadenceUI/Settings/SettingsSheets.swift.
/// </summary>
public partial class SettingsSheets : UserControl
{
    public SettingsSheets()
    {
        InitializeComponent();
    }
}
