using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Story view — recap story pager overlay.
/// Matches macOS CadenceUI/Recap/StoryView.swift.
/// </summary>
public partial class StoryView : UserControl
{
    public StoryView()
    {
        InitializeComponent();
    }
}
