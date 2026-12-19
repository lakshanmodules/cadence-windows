using System;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Split bar — diverging bar showing two values left and right of center.
/// Matches macOS Cadence Charts/SplitBar.swift.
/// </summary>
public partial class SplitBar : UserControl
{
    public static readonly DependencyProperty LeftValueProperty =
        DependencyProperty.Register(nameof(LeftValue), typeof(double), typeof(SplitBar),
            new PropertyMetadata(0.0, OnValuesChanged));

    public static readonly DependencyProperty RightValueProperty =
        DependencyProperty.Register(nameof(RightValue), typeof(double), typeof(SplitBar),
            new PropertyMetadata(0.0, OnValuesChanged));

    public static readonly DependencyProperty LeftLabelProperty =
        DependencyProperty.Register(nameof(LeftLabel), typeof(string), typeof(SplitBar),
            new PropertyMetadata(null));

    public static readonly DependencyProperty RightLabelProperty =
        DependencyProperty.Register(nameof(RightLabel), typeof(string), typeof(SplitBar),
            new PropertyMetadata(null));

    public double LeftValue
    {
        get => (double)GetValue(LeftValueProperty);
        set => SetValue(LeftValueProperty, value);
    }

    public double RightValue
    {
        get => (double)GetValue(RightValueProperty);
        set => SetValue(RightValueProperty, value);
    }

    public string? LeftLabel
    {
        get => (string?)GetValue(LeftLabelProperty);
        set => SetValue(LeftLabelProperty, value);
    }

    public string? RightLabel
    {
        get => (string?)GetValue(RightLabelProperty);
        set => SetValue(RightLabelProperty, value);
    }

    public SplitBar()
    {
        InitializeComponent();
    }

    private static void OnValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitBar self)
            self.Render();
    }

    private void Render()
    {
        double width = BarCanvas.ActualWidth > 0 ? BarCanvas.ActualWidth : 400;
        double height = BarCanvas.ActualHeight > 0 ? BarCanvas.ActualHeight : 60;

        double total = LeftValue + RightValue;
        if (total <= 0) return;

        double centerX = width / 2;
        double maxBarWidth = width / 2 - 20;

        double leftWidth = LeftValue / total * maxBarWidth;
        double rightWidth = RightValue / total * maxBarWidth;

        LeftBar.Width = Math.Max(4, leftWidth);
        Canvas.SetLeft(LeftBar, centerX - leftWidth);
        Canvas.SetTop(LeftBar, (height - 16) / 2);

        RightBar.Width = Math.Max(4, rightWidth);
        Canvas.SetLeft(RightBar, centerX);
        Canvas.SetTop(RightBar, (height - 16) / 2);

        CenterLine.X1 = centerX;
        CenterLine.X2 = centerX;
        Canvas.SetLeft(CenterLine, 0);
        Canvas.SetTop(CenterLine, (height - 16) / 2);
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        Render();
    }
}
