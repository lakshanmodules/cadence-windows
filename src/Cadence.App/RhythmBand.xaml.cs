using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using System.Windows.Media;

namespace Cadence.App;

/// <summary>
/// Rhythm band — usual range band with an actual-position marker.
/// Matches macOS Cadence Charts/RhythmBand.swift.
/// </summary>
public partial class RhythmBand : UserControl
{
    public static readonly DependencyProperty UsualLowProperty =
        DependencyProperty.Register(nameof(UsualLow), typeof(double), typeof(RhythmBand),
            new PropertyMetadata(0.0, OnValuesChanged));

    public static readonly DependencyProperty UsualHighProperty =
        DependencyProperty.Register(nameof(UsualHigh), typeof(double), typeof(RhythmBand),
            new PropertyMetadata(0.0, OnValuesChanged));

    public static readonly DependencyProperty ActualProperty =
        DependencyProperty.Register(nameof(Actual), typeof(double), typeof(RhythmBand),
            new PropertyMetadata(0.0, OnValuesChanged));

    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(nameof(Status), typeof(string), typeof(RhythmBand),
            new PropertyMetadata(null, OnStatusChanged));

    public double UsualLow
    {
        get => (double)GetValue(UsualLowProperty);
        set => SetValue(UsualLowProperty, value);
    }

    public double UsualHigh
    {
        get => (double)GetValue(UsualHighProperty);
        set => SetValue(UsualHighProperty, value);
    }

    public double Actual
    {
        get => (double)GetValue(ActualProperty);
        set => SetValue(ActualProperty, value);
    }

    public string? Status
    {
        get => (string?)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public RhythmBand()
    {
        InitializeComponent();
    }

    private static void OnValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is RhythmBand self)
            self.Render();
    }

    private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is RhythmBand self)
            self.StatusText.Text = e.NewValue as string ?? string.Empty;
    }

    private void Render()
    {
        double width = BandCanvas.ActualWidth > 0 ? BandCanvas.ActualWidth : 400;
        double height = BandCanvas.ActualHeight > 0 ? BandCanvas.ActualHeight : 60;

        // Map values 0-10 to canvas width (with padding)
        double pad = 20;
        double plotWidth = width - 2 * pad;

        double usualLeft = pad + UsualLow / 10.0 * plotWidth;
        double usualRight = pad + UsualHigh / 10.0 * plotWidth;
        double usualWidth = Math.Max(4, usualRight - usualLeft);

        UsualBand.Width = usualWidth;
        Canvas.SetLeft(UsualBand, usualLeft);
        Canvas.SetTop(UsualBand, (height - 14) / 2);

        double actualX = pad + Actual / 10.0 * plotWidth;
        Canvas.SetLeft(ActualMarker, actualX - 5);
        Canvas.SetTop(ActualMarker, (height - 10) / 2);
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        Render();
    }
}
