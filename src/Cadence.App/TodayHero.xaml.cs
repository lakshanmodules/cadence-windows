using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Today hero — day color world, kicker, headline, sentence, pills.
/// Matches macOS CadenceUI/Window/Today/TodayHero.swift.
/// </summary>
public partial class TodayHero : UserControl
{
    public TodayHero()
    {
        InitializeComponent();
    }
}
