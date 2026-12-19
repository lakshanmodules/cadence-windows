using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using Application = System.Windows.Application;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;

namespace Cadence.App;

/// <summary>
/// Consistency calendar — heatmap of workday consistency over the past weeks.
/// Each cell is a day, colored by activity level.
/// Matches macOS Cadence Charts/ConsistencyCalendar.swift.
/// </summary>
public partial class ConsistencyCalendar : UserControl
{
    public static readonly DependencyProperty DaysProperty =
        DependencyProperty.Register(nameof(Days), typeof(IList<CalendarDay>), typeof(ConsistencyCalendar),
            new PropertyMetadata(null, OnDaysChanged));

    public IList<CalendarDay> Days
    {
        get => (IList<CalendarDay>)GetValue(DaysProperty);
        set => SetValue(DaysProperty, value);
    }

    public ConsistencyCalendar()
    {
        InitializeComponent();
        Days = new ObservableCollection<CalendarDay>();
    }

    private static void OnDaysChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ConsistencyCalendar self && e.NewValue is IList<CalendarDay> days)
        {
            self.CalendarGrid.ItemsSource = days;
        }
    }
}

/// <summary>One day cell in the consistency calendar.</summary>
public sealed class CalendarDay : DependencyObject
{
    public static readonly DependencyProperty DateProperty =
        DependencyProperty.Register(nameof(Date), typeof(DateTime), typeof(CalendarDay));

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(CalendarDay));

    public static readonly DependencyProperty LevelProperty =
        DependencyProperty.Register(nameof(Level), typeof(double), typeof(CalendarDay));

    public static readonly DependencyProperty ColorProperty =
        DependencyProperty.Register(nameof(Color), typeof(Brush), typeof(CalendarDay));

    public DateTime Date
    {
        get => (DateTime)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public double Level
    {
        get => (double)GetValue(LevelProperty);
        set => SetValue(LevelProperty, value);
    }

    public Brush Color
    {
        get => (Brush)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public CalendarDay()
    {
        Color = (Brush)Application.Current.FindResource("ColorTrack");
    }
}
