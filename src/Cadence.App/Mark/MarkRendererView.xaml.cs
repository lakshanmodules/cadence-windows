using System.Windows.Controls;
using Cadence.Core.Mark;
using DayState = Cadence.Core.Day.DayStory.DayState;

namespace Cadence.App.Mark;

/// <summary>
/// WPF view for MarkRenderer — demonstrates rendering a MarkForm to a bitmap.
/// Matches macOS Cadence MarkRenderer view.
/// </summary>
public partial class MarkRendererView : System.Windows.Controls.UserControl
{
    public MarkRendererView()
    {
        InitializeComponent();
        RenderSample();
    }

    private void RenderSample()
    {
        // Render a sealed-state mark as the sample
        var form = Cadence.Core.Mark.MarkForm.FromState(Cadence.Core.Day.DayStory.DayState.Sealed);
        var bitmap = MarkRenderer.Render(form, 1.0);
        RenderedMark.Source = bitmap;
    }
}
