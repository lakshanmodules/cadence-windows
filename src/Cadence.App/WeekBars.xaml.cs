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
/// Week bars — bar chart for the past 7 days.
/// Matches macOS Cadence Charts/WeekBars.swift.
/// </summary>
public partial class WeekBars : UserControl
{
    public static readonly DependencyProperty DaysProperty =
        DependencyProperty.Register(nameof(Days), typeof(IList<WeekDay>), typeof(WeekBars),
            new PropertyMetadata(null, OnDaysChanged));

    public IList<WeekDay> Days
    {
        get => (IList<WeekDay>)GetValue(DaysProperty);
        set => SetValue(DaysProperty, value);
    }

    public WeekBars()
    {
        InitializeComponent();
        Days = new List<WeekDay>();
        // Re-render once the canvas has been laid out at its real size. Without this,
        // a Days value set before layout would draw at the fallback 400x140 box.
        BarsCanvas.SizeChanged += (_, _) =>
        {
            if (Days is IList<WeekDay> days && days.Count > 0)
                RenderChart(days);
        };
    }

    private static void OnDaysChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is WeekBars self && e.NewValue is IList<WeekDay> days)
        {
            self.RenderChart(days);
        }
    }

    private void RenderChart(IList<WeekDay> days)
    {
        BarsCanvas.Children.Clear();

        if (days.Count == 0) return;

        double width = BarsCanvas.ActualWidth > 0 ? BarsCanvas.ActualWidth : 400;
        double height = BarsCanvas.ActualHeight > 0 ? BarsCanvas.ActualHeight : 140;
        double baselineY = height - 30;

        double maxVal = 1.0;
        foreach (var d in days)
            if (d.Value > maxVal) maxVal = d.Value;

        double stepX = width / Math.Max(1, days.Count);
        double barWidth = stepX * 0.6;

        var familyColors = new Brush[]
        {
            (Brush)Application.Current.FindResource("ColorFamilyDelivery"),
            (Brush)Application.Current.FindResource("ColorFamilyReview"),
            (Brush)Application.Current.FindResource("ColorFamilyInitiative"),
            (Brush)Application.Current.FindResource("ColorFamilyOwnership"),
        };

        for (int i = 0; i < days.Count; i++)
        {
            var day = days[i];
            double barHeight = day.Value / maxVal * 80;
            double x = i * stepX + (stepX - barWidth) / 2;
            double y = baselineY - barHeight;

            var bar = new Rectangle
            {
                Width = barWidth,
                Height = barHeight,
                Fill = familyColors[i % familyColors.Length],
                RadiusX = 2,
                RadiusY = 2
            };
            Canvas.SetLeft(bar, x);
            Canvas.SetTop(bar, y);
            BarsCanvas.Children.Add(bar);

            var label = new TextBlock
            {
                Text = day.Label,
                Foreground = (Brush)Application.Current.FindResource("ColorInk3"),
                FontSize = 10,
                Width = barWidth,
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(label, x);
            Canvas.SetTop(label, baselineY + 4);
            BarsCanvas.Children.Add(label);
        }
    }
}

/// <summary>One day in the week bars chart.</summary>
public sealed class WeekDay : DependencyObject
{
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(WeekDay));

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(double), typeof(WeekDay));

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
}
