using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cadence.App.Panel
{
    /// <summary>
    /// Style constants and helpers for the Panel view.
    /// </summary>
    public static class PanelStyle
    {
        // Colors
        public static readonly Brush Background = new SolidColorBrush(Color.FromRgb(0x2C, 0x2C, 0x2E));
        public static readonly Brush ItemBackground = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C));
        public static readonly Brush TextPrimary = Brushes.White;
        public static readonly Brush TextSecondary = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93));
        public static readonly Brush TextTertiary = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66));
        public static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF));
        public static readonly Brush AccentDark = new SolidColorBrush(Color.FromRgb(0x2A, 0x0E, 0x04));
        public static readonly Brush Divider = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C));

        // Typography
        public static readonly FontFamily FontFamily = new FontFamily("Segoe UI, system-ui, -apple-system, sans-serif");
        public static readonly FontFamily FontFamilyMono = new FontFamily("Cascadia Code, Consolas, monospace");

        public const double FontSizeDay = 14;
        public const double FontSizeSection = 11;
        public const double FontSizeItem = 13;
        public const double FontSizeTime = 11;
        public const double FontSizeHint = 11;
        public const double FontSizeButton = 12;

        // Spacing
        public const double PaddingPanel = 20;
        public const double MarginSection = 12;
        public const double MarginItem = 6;
        public const double MarginHint = 8;
        public const double WidthTime = 40;
        public const double WidthMark = 28;
        public const double HeightMark = 28;

        // Corner radius
        public const double RadiusPanel = 12;
        public const double RadiusItem = 6;

        /// <summary>
        /// Apply panel background style.
        /// </summary>
        public static void ApplyPanelStyle(Border panel)
        {
            panel.Background = Background;
            panel.CornerRadius = new CornerRadius(RadiusPanel);
            panel.Padding = new Thickness(PaddingPanel);
        }

        /// <summary>
        /// Apply item background style.
        /// </summary>
        public static void ApplyItemStyle(Border item)
        {
            item.Background = ItemBackground;
            item.CornerRadius = new CornerRadius(RadiusItem);
            item.Padding = new Thickness(10, 8, 10, 8);
            item.Margin = new Thickness(0, 0, 0, MarginItem);
        }

        /// <summary>
        /// Apply button style.
        /// </summary>
        public static void ApplyButtonStyle(Button button)
        {
            button.Background = Brushes.Transparent;
            button.BorderThickness = new Thickness(0);
            button.Foreground = Accent;
            button.FontSize = FontSizeButton;
            button.FontWeight = FontWeights.SemiBold;
            button.Cursor = System.Windows.Input.Cursors.Hand;
            button.Padding = new Thickness(4);
        }

        /// <summary>
        /// Apply close button style.
        /// </summary>
        public static void ApplyCloseButtonStyle(Button button)
        {
            button.Background = Brushes.Transparent;
            button.BorderThickness = new Thickness(0);
            button.Foreground = TextSecondary;
            button.FontSize = 14;
            button.Cursor = System.Windows.Input.Cursors.Hand;
            button.Padding = new Thickness(4);
        }

        /// <summary>
        /// Create the panel mark (circle with C).
        /// </summary>
        public static Grid CreateMark()
        {
            var grid = new Grid
            {
                Width = WidthMark,
                Height = HeightMark
            };

            var circle = new Ellipse
            {
                Fill = Accent
            };
            grid.Children.Add(circle);

            var text = new TextBlock
            {
                Text = "C",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = AccentDark,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            grid.Children.Add(text);

            return grid;
        }

        /// <summary>
        /// Create a divider line.
        /// </summary>
        public static Border CreateDivider()
        {
            return new Border
            {
                Height = 1,
                Background = Divider,
                Margin = new Thickness(0, MarginSection, 0, MarginSection)
            };
        }
    }
}