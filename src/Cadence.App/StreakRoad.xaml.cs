using System;
using System.Collections.Generic;
using System.Windows;
using Application = System.Windows.Application;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;

namespace Cadence.App;

/// <summary>
/// Streak road — current streak with a road ahead and a position marker.
/// Matches macOS Cadence Charts/StreakRoad.swift.
/// </summary>
public partial class StreakRoad : UserControl
{
    public static readonly DependencyProperty StreakDaysProperty =
        DependencyProperty.Register(nameof(StreakDays), typeof(int), typeof(StreakRoad),
            new PropertyMetadata(0, OnValuesChanged));

    public static readonly DependencyProperty TargetDaysProperty =
        DependencyProperty.Register(nameof(TargetDays), typeof(int), typeof(StreakRoad),
            new PropertyMetadata(7, OnValuesChanged));

    public int StreakDays
    {
        get => (int)GetValue(StreakDaysProperty);
        set => SetValue(StreakDaysProperty, value);
    }

    public int TargetDays
    {
        get => (int)GetValue(TargetDaysProperty);
        set => SetValue(TargetDaysProperty, value);
    }

    public StreakRoad()
    {
        InitializeComponent();
        StreakDots.ItemsSource = new List<StreakDot>();
    }

    private static void OnValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is StreakRoad self)
            self.Render();
    }

    private void Render()
    {
        var dots = new List<StreakDot>();
        double width = RoadCanvas.ActualWidth > 0 ? RoadCanvas.ActualWidth : 400;
        double pad = 20;
        double plotWidth = width - 2 * pad;
        double step = plotWidth / Math.Max(1, TargetDays - 1);

        double roadY = 30;
        Canvas.SetLeft(RoadLine, pad);
        RoadLine.X2 = width - pad;
        Canvas.SetTop(RoadLine, roadY);

        for (int i = 0; i < TargetDays; i++)
        {
            bool active = i < StreakDays;
            var brush = active
                ? (Brush)Application.Current.FindResource("ColorGood")
                : (Brush)Application.Current.FindResource("ColorTrack");
            dots.Add(new StreakDot { X = pad + i * step, Color = brush });
        }

        StreakDots.ItemsSource = dots;

        double currentX = pad + Math.Min(StreakDays, TargetDays - 1) * step;
        Canvas.SetLeft(CurrentMarker, currentX - 6);
        Canvas.SetTop(CurrentMarker, 24);
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        Render();
    }
}

/// <summary>One dot on the streak road.</summary>
public sealed class StreakDot : DependencyObject
{
    public static readonly DependencyProperty XProperty =
        DependencyProperty.Register(nameof(X), typeof(double), typeof(StreakDot));

    public static readonly DependencyProperty ColorProperty =
        DependencyProperty.Register(nameof(Color), typeof(Brush), typeof(StreakDot));

    public double X
    {
        get => (double)GetValue(XProperty);
        set => SetValue(XProperty, value);
    }

    public Brush Color
    {
        get => (Brush)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }
}
