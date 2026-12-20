using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cadence.App.Panel
{
    /// <summary>
    /// Shared panel UI components: dividers, section titles, item containers.
    /// </summary>
    public static class PanelParts
    {
        /// <summary>
        /// Create a divider line.
        /// </summary>
        public static Border CreateDivider()
        {
            return new Border
            {
                Height = 1,
                Background = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C)),
                Margin = new Thickness(0, 12, 0, 12)
            };
        }

        /// <summary>
        /// Create a section title.
        /// </summary>
        public static TextBlock CreateSectionTitle(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                Margin = new Thickness(0, 0, 0, 8)
            };
        }

        /// <summary>
        /// Create an item container border.
        /// </summary>
        public static Border CreateItemContainer(UIElement content)
        {
            return new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 6),
                Child = content
            };
        }

        /// <summary>
        /// Create a time label.
        /// </summary>
        public static TextBlock CreateTimeLabel(string time)
        {
            return new TextBlock
            {
                Text = time,
                FontSize = 11,
                FontFamily = new FontFamily("Cascadia Code, Consolas, monospace"),
                Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                VerticalAlignment = VerticalAlignment.Center,
                Width = 40
            };
        }

        /// <summary>
        /// Create a description label.
        /// </summary>
        public static TextBlock CreateDescription(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 13,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        /// <summary>
        /// Create a checkbox for plan items.
        /// </summary>
        public static CheckBox CreateCheckbox(bool isChecked)
        {
            return new CheckBox
            {
                IsChecked = isChecked,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
        }

        /// <summary>
        /// Create the panel mark (circle with C).
        /// </summary>
        public static Grid CreateMark()
        {
            var grid = new Grid
            {
                Width = 28,
                Height = 28
            };

            var circle = new Ellipse
            {
                Fill = new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF))
            };
            grid.Children.Add(circle);

            var text = new TextBlock
            {
                Text = "C",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(0x2A, 0x0E, 0x04)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            grid.Children.Add(text);

            return grid;
        }

        /// <summary>
        /// Create the panel day label.
        /// </summary>
        public static TextBlock CreateDayLabel(string dayText)
        {
            return new TextBlock
            {
                Text = dayText,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 0, 0)
            };
        }

        /// <summary>
        /// Create the panel close button.
        /// </summary>
        public static Button CreateCloseButton(RoutedEventHandler clickHandler)
        {
            var button = new Button
            {
                Content = "✕",
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                FontSize = 14,
                Cursor = System.Windows.Input.Cursors.Hand,
                Padding = new Thickness(4)
            };
            button.Click += clickHandler;
            return button;
        }

        /// <summary>
        /// Create the panel footer button.
        /// </summary>
        public static Button CreateFooterButton(string text, RoutedEventHandler clickHandler)
        {
            var button = new Button
            {
                Content = text,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF)),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Cursor = System.Windows.Input.Cursors.Hand,
                Padding = new Thickness(4)
            };
            button.Click += clickHandler;
            return button;
        }

        /// <summary>
        /// Create the panel hint text.
        /// </summary>
        public static TextBlock CreateHint(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                Margin = new Thickness(0, 8, 0, 0)
            };
        }
    }
}