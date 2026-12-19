using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Today band — items per workday rhythm chart.
/// Matches macOS CadenceUI/Window/Today/TodayBandView.swift.
/// </summary>
public partial class TodayBandView : UserControl
{
    public TodayBandView()
    {
        InitializeComponent();
    }
}
