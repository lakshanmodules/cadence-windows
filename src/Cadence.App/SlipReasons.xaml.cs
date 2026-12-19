using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;

namespace Cadence.App;

/// <summary>
/// Slip reasons — horizontal bars showing why tasks slipped (blocked, deprioritized,
/// overflow, wrong estimate).
/// Matches macOS Cadence Charts/SlipReasons.swift.
/// </summary>
public partial class SlipReasons : UserControl
{
    public static readonly DependencyProperty ReasonsProperty =
        DependencyProperty.Register(nameof(Reasons), typeof(IList<SlipReasonItem>), typeof(SlipReasons),
            new PropertyMetadata(null, OnReasonsChanged));

    public IList<SlipReasonItem> Reasons
    {
        get => (IList<SlipReasonItem>)GetValue(ReasonsProperty);
        set => SetValue(ReasonsProperty, value);
    }

    public SlipReasons()
    {
        InitializeComponent();
        Reasons = new List<SlipReasonItem>();
    }

    private static void OnReasonsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SlipReasons self && e.NewValue is IList<SlipReasonItem> reasons)
        {
            self.ReasonsList.ItemsSource = reasons;
        }
    }
}

/// <summary>One slip reason bar.</summary>
public sealed class SlipReasonItem : DependencyObject
{
    public static readonly DependencyProperty ReasonProperty =
        DependencyProperty.Register(nameof(Reason), typeof(string), typeof(SlipReasonItem));

    public static readonly DependencyProperty CountProperty =
        DependencyProperty.Register(nameof(Count), typeof(int), typeof(SlipReasonItem));

    public static readonly DependencyProperty WidthProperty =
        DependencyProperty.Register(nameof(Width), typeof(double), typeof(SlipReasonItem));

    public static readonly DependencyProperty ColorProperty =
        DependencyProperty.Register(nameof(Color), typeof(Brush), typeof(SlipReasonItem));

    public string Reason
    {
        get => (string)GetValue(ReasonProperty);
        set => SetValue(ReasonProperty, value);
    }

    public int Count
    {
        get => (int)GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    public double Width
    {
        get => (double)GetValue(WidthProperty);
        set => SetValue(WidthProperty, value);
    }

    public Brush Color
    {
        get => (Brush)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }
}
