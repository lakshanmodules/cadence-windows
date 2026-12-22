using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Cadence.Core.Mark;
using DayState = Cadence.Core.Day.DayStory.DayState;

namespace Cadence.App.Mark;

/// <summary>
/// WPF view for MarkForm — renders a mark from a day state using MarkRenderer.
/// Matches macOS Cadence MarkForm view.
/// </summary>
public partial class MarkForm : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty StateProperty =
        DependencyProperty.Register(nameof(State), typeof(Cadence.Core.Day.DayStory.DayState), typeof(MarkForm),
            new PropertyMetadata(Cadence.Core.Day.DayStory.DayState.NothingLogged, OnStateChanged));

    public Cadence.Core.Day.DayStory.DayState State
    {
        get => (Cadence.Core.Day.DayStory.DayState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public MarkForm()
    {
        InitializeComponent();
    }

    private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MarkForm view)
        {
            view.RenderMark();
        }
    }

    private void RenderMark()
    {
        var form = Cadence.Core.Mark.MarkForm.FromState(Cadence.Core.Day.DayStory.DayState.NothingLogged);
        var bitmap = MarkRenderer.Render(form, 1.0);
        MarkImage.Source = bitmap;
        MarkLabel.Text = form.ColourRole;
    }
}
