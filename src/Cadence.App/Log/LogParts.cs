using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cadence.App.Log
{
    /// <summary>
    /// Shared log UI components: day headers, entry containers, empty states.
    /// </summary>
    public static class LogParts
    {
        /// <summary>
        /// Create a day header with date and entry count.
        /// </summary>
        public static TextBlock CreateDayHeader(string day, int entryCount)
        {
            return new TextBlock
            {
                Text = $"{day} · {entryCount} entries",
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                Margin = new Thickness(0, 0, 0, 8)
            };
        }

        /// <summary>
        /// Create an entry container border.
        /// </summary>
        public static Border CreateEntryContainer(UIElement content)
        {
            return new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x2C, 0x2C, 0x2E)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(0, 0, 0, 1),
                Child = content
            };
        }

        /// <summary>
        /// Create an empty state message.
        /// </summary>
        public static TextBlock CreateEmptyState(string message)
        {
            return new TextBlock
            {
                Text = message,
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(24),
                TextWrapping = TextWrapping.Wrap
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
        /// Create a family color dot.
        /// </summary>
        public static Ellipse CreateFamilyDot(string colorHex)
        {
            var color = (Color)ColorConverter.ConvertFromString(colorHex);
            return new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = new SolidColorBrush(color),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
        }

        /// <summary>
        /// Create a title label.
        /// </summary>
        public static TextBlock CreateTitle(string title)
        {
            return new TextBlock
            {
                Text = title,
                FontSize = 13,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
        }

        /// <summary>
        /// Create a ticket label.
        /// </summary>
        public static TextBlock CreateTicket(string ticket)
        {
            return new TextBlock
            {
                Text = ticket,
                FontSize = 10,
                FontFamily = new FontFamily("Cascadia Code, Consolas, monospace"),
                Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
        }

        /// <summary>
        /// Create an origin label.
        /// </summary>
        public static TextBlock CreateOrigin(string origin)
        {
            return new TextBlock
            {
                Text = origin,
                FontSize = 10,
                FontFamily = new FontFamily("Cascadia Code, Consolas, monospace"),
                Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                VerticalAlignment = VerticalAlignment.Center
            };
        }
    }
}