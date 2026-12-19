using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Count tiles — big number tiles showing key metrics.
/// Matches macOS Cadence Charts/CountTiles.swift.
/// </summary>
public partial class CountTiles : UserControl
{
    public static readonly DependencyProperty ItemsProperty =
        DependencyProperty.Register(nameof(Items), typeof(IList<CountTile>), typeof(CountTiles),
            new PropertyMetadata(null, OnItemsChanged));

    public IList<CountTile> Items
    {
        get => (IList<CountTile>)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public CountTiles()
    {
        InitializeComponent();
        Items = new List<CountTile>();
    }

    private static void OnItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is CountTiles self && e.NewValue is IList<CountTile> items)
        {
            self.TilesGrid.ItemsSource = items;
        }
    }
}

/// <summary>One count tile.</summary>
public sealed class CountTile : DependencyObject
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(CountTile));

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(CountTile));

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }
}
