using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cadence.App.Settings
{
    /// <summary>
    /// UI components for settings rows: label, description, control.
    /// </summary>
    public static class SettingsRows
    {
        /// <summary>
        /// Create a settings row with label, description, and control.
        /// </summary>
        public static Grid CreateRow(string label, string description, UIElement control)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Left side: label + description
            var leftPanel = new StackPanel();
            
            var labelText = new TextBlock
            {
                Text = label,
                FontSize = 13,
                FontWeight = FontWeights.Medium,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 2)
            };
            leftPanel.Children.Add(labelText);

            if (!string.IsNullOrEmpty(description))
            {
                var descText = new TextBlock
                {
                    Text = description,
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                    TextWrapping = TextWrapping.Wrap
                };
                leftPanel.Children.Add(descText);
            }

            Grid.SetColumn(leftPanel, 0);
            grid.Children.Add(leftPanel);

            // Right side: control
            Grid.SetColumn(control, 1);
            grid.Children.Add(control);

            return grid;
        }

        /// <summary>
        /// Create a settings section container.
        /// </summary>
        public static Border CreateSection(string title, params UIElement[] rows)
        {
            var panel = new StackPanel();

            if (!string.IsNullOrEmpty(title))
            {
                var titleText = new TextBlock
                {
                    Text = title,
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                    Margin = new Thickness(0, 0, 0, 12)
                };
                panel.Children.Add(titleText);
            }

            foreach (var row in rows)
            {
                var rowBorder = new Border
                {
                    Padding = new Thickness(0, 8, 0, 8),
                    Child = row
                };
                
                if (row != rows[0])
                {
                    rowBorder.BorderThickness = new Thickness(0, 1, 0, 0);
                    rowBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C));
                }

                panel.Children.Add(rowBorder);
            }

            return new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x2C, 0x2C, 0x2E)),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(20),
                Margin = new Thickness(0, 0, 0, 16),
                Child = panel
            };
        }

        /// <summary>
        /// Create a settings button.
        /// </summary>
        public static Button CreateButton(string text, RoutedEventHandler click)
        {
            var button = new Button
            {
                Content = text,
                Background = new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF)),
                Foreground = new SolidColorBrush(Color.FromRgb(0x2A, 0x0E, 0x04)),
                BorderThickness = new Thickness(0),
                Padding = new Thickness(12, 6, 12, 6),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            button.Click += click;
            return button;
        }

        /// <summary>
        /// Create a settings toggle switch.
        /// </summary>
        public static ToggleButton CreateToggle(bool isOn)
        {
            return new ToggleButton
            {
                IsChecked = isOn,
                Width = 36,
                Height = 20,
                Background = isOn ? new SolidColorBrush(Color.FromRgb(0x32, 0xD7, 0x4B)) : new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }

        /// <summary>
        /// Create a settings text display.
        /// </summary>
        public static TextBlock CreateText(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                VerticalAlignment = VerticalAlignment.Center
            };
        }
    }
}