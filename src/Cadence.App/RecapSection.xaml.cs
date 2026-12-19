using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Recap section — weekly/monthly/cycle hub cards.
/// Matches macOS CadenceUI/Window/RecapSection.swift.
/// </summary>
public partial class RecapSection : UserControl
{
    public RecapSection()
    {
        InitializeComponent();
    }
}
