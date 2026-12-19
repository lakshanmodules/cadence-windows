using System;
using System.Collections.Generic;
using System.Windows;
using Application = System.Windows.Application;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;
using Rectangle = System.Windows.Shapes.Rectangle;
using System.Windows.Shapes;

namespace Cadence.App;

/// <summary>
/// Day shape chart — activity level by hour of the day.
/// Matches macOS Cadence Charts/DayShapeChart.swift.
/// </summary>
public partial class DayShapeChart : UserControl
{
    public static readonly DependencyProperty HoursProperty =
        DependencyProperty.Register(nameof(Hours), typeof(IList<HourActivity>), typeof(DayShapeChart),
            new PropertyMetadata(null, OnHoursChanged));

    public IList<HourActivity> Hours
    {
        get => (IList<HourActivity>)GetValue(HoursProperty);
        set => SetValue(HoursProperty, value);
    }

    public DayShapeChart()
    {
        InitializeComponent();
        Hours = new List<HourActivity>();
    }

    private static void OnHoursChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DayShapeChart self && e.NewValue is IList<HourActivity> hours)
        {
            self.RenderChart(hours);
        }
    }

    private void RenderChart(IList<HourActivity> hours)
    {
        ChartCanvas.Children.Clear();

        if (hours.Count == 0) return;

        double width = ChartCanvas.ActualWidth > 0 ? ChartCanvas.ActualWidth : 400;
        double height = ChartCanvas.ActualHeight > 0 ? ChartCanvas.ActualHeight : 120;
        double maxVal = 1.0;
        foreach (var h in hours)
            if (h.Level > maxVal) maxVal = h.Level;

        double stepX = width / Math.Max(1, hours.Count - 1);
        double baselineY = 100;

        // Draw bars
        for (int i = 0; i < hours.Count; i++)
        {
            var h = hours[i];
            double barHeight = (h.Level / maxVal) * 70;
            double x = i * stepX;
            double y = baselineY - barHeight;

            var bar = new Rectangle
            {
                Width = Math.Max(2, stepX * 0.6),
                Height = barHeight,
                Fill = h.Level > 0.5
                    ? (Brush)Application.Current.FindResource("ColorGood")
                    : (Brush)Application.Current.FindResource("ColorInk3"),
                Opacity = 0.8
            };
            Canvas.SetLeft(bar, x + (stepX - bar.Width) / 2);
            Canvas.SetTop(bar, y);
            ChartCanvas.Children.Add(bar);
        }
    }
}

/// <summary>Activity level for one hour.</summary>
public sealed class HourActivity : DependencyObject
{
    public static readonly DependencyProperty HourProperty =
        DependencyProperty.Register(nameof(Hour), typeof(int), typeof(HourActivity));

    public static readonly DependencyProperty LevelProperty =
        DependencyProperty.Register(nameof(Level), typeof(double), typeof(HourActivity));

    public int Hour
    {
        get => (int)GetValue(HourProperty);
        set => SetValue(HourProperty, value);
    }

    public double Level
    {
        get => (double)GetValue(LevelProperty);
        set => SetValue(LevelProperty, value);
    }
}
