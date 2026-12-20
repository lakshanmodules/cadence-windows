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
/// Strata — layered/stacked area chart showing different categories over time.
/// Matches macOS Cadence Charts/Strata.swift.
/// </summary>
public partial class Strata : UserControl
{
    public static readonly DependencyProperty LayersProperty =
        DependencyProperty.Register(nameof(Layers), typeof(IList<Stratum>), typeof(Strata),
            new PropertyMetadata(null, OnLayersChanged));

    public IList<Stratum> Layers
    {
        get => (IList<Stratum>)GetValue(LayersProperty);
        set => SetValue(LayersProperty, value);
    }

    public Strata()
    {
        InitializeComponent();
        Layers = new List<Stratum>();
    }

    private static void OnLayersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Strata self && e.NewValue is IList<Stratum> layers)
        {
            self.RenderChart(layers);
        }
    }

    private void RenderChart(IList<Stratum> layers)
    {
        StrataCanvas.Children.Clear();

        if (layers.Count == 0) return;

        double width = StrataCanvas.ActualWidth > 0 ? StrataCanvas.ActualWidth : 400;
        double height = StrataCanvas.ActualHeight > 0 ? StrataCanvas.ActualHeight : 120;
        double baselineY = height - 20;

        var colors = new Brush[]
        {
            (Brush)Application.Current.FindResource("ColorFamilyDelivery"),
            (Brush)Application.Current.FindResource("ColorFamilyReview"),
            (Brush)Application.Current.FindResource("ColorFamilyInitiative"),
            (Brush)Application.Current.FindResource("ColorFamilyOwnership"),
            (Brush)Application.Current.FindResource("ColorFamilyLeadership"),
            (Brush)Application.Current.FindResource("ColorFamilyAI"),
        };

        double stepX = width / Math.Max(1, layers.Count - 1);

        // Normalize by the tallest stack so raw counts render proportionally
        // instead of overflowing the canvas.
        double maxTotal = 1.0;
        for (int i = 0; i < layers.Count; i++)
        {
            double total = 0;
            foreach (var v in layers[i].Values)
                total += v;
            if (total > maxTotal)
                maxTotal = total;
        }

        // Compute stack heights
        for (int i = 0; i < layers.Count; i++)
        {
            var layer = layers[i];
            double y = baselineY;
            for (int j = 0; j < layer.Values.Count; j++)
            {
                double h = layer.Values[j] / maxTotal * (height - 40);
                if (h > 0)
                {
                    var rect = new Rectangle
                    {
                        Width = Math.Max(2, stepX * 0.8),
                        Height = h,
                        Fill = colors[j % colors.Length],
                        Opacity = 0.8
                    };
                    Canvas.SetLeft(rect, i * stepX + (stepX - rect.Width) / 2);
                    Canvas.SetTop(rect, y - h);
                    StrataCanvas.Children.Add(rect);
                }
                y -= h;
            }
        }
    }
}

/// <summary>One stratum (layer) with values per category.</summary>
public sealed class Stratum : DependencyObject
{
    public static readonly DependencyProperty NameProperty =
        DependencyProperty.Register(nameof(Name), typeof(string), typeof(Stratum));

    public static readonly DependencyProperty ValuesProperty =
        DependencyProperty.Register(nameof(Values), typeof(IList<double>), typeof(Stratum));

    public string Name
    {
        get => (string)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    public IList<double> Values
    {
        get => (IList<double>)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }
}
