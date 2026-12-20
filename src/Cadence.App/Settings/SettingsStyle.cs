using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cadence.App.Settings
{
    /// <summary>
    /// Style constants and helpers for the Settings view.
    /// </summary>
    public static class SettingsStyle
    {
        // Colors
        public static readonly Brush CardBackground = new SolidColorBrush(Color.FromRgb(0x2C, 0x2C, 0x2E));
        public static readonly Brush TextPrimary = Brushes.White;
        public static readonly Brush TextSecondary = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93));
        public static readonly Brush TextTertiary = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66));
        public static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF));
        public static readonly Brush AccentDark = new SolidColorBrush(Color.FromRgb(0x2A, 0x0E, 0x04));
        public static readonly Brush Success = new SolidColorBrush(Color.FromRgb(0x32, 0xD7, 0x4B));
        public static readonly Brush Border = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C));

        // Typography
        public static readonly FontFamily FontFamily = new FontFamily("Segoe UI, system-ui, -apple-system, sans-serif");
        public const double FontSizeTitle = 18;
        public const double FontSizeSectionHeader = 11;
        public const double FontSizeLabel = 13;
        public const double FontSizeDescription = 11;
        public const double FontSizeButton = 11;

        // Spacing
        public const double PaddingCard = 20;
        public const double MarginSection = 16;
        public const double MarginRow = 8;
        public const double MarginLabel = 2;

        // Corner radius
        public const double RadiusCard = 12;
        public const double RadiusButton = 6;

        /// <summary>
        /// Apply card style to a border.
        /// </summary>
        public static void ApplyCardStyle(Border border)
        {
            border.Background = CardBackground;
            border.CornerRadius = new CornerRadius(RadiusCard);
            border.Padding = new Thickness(PaddingCard);
            border.Margin = new Thickness(0, 0, 0, MarginSection);
        }

        /// <summary>
        /// Apply button style to a button.
        /// </summary>
        public static void ApplyButtonStyle(Button button)
        {
            button.Background = Accent;
            button.Foreground = AccentDark;
            button.BorderThickness = new Thickness(0);
            button.Padding = new Thickness(12, 6, 12, 6);
            button.FontSize = FontSizeButton;
            button.FontWeight = FontWeights.SemiBold;
            button.Cursor = System.Windows.Input.Cursors.Hand;
        }

        /// <summary>
        /// Apply toggle style to a toggle button.
        /// </summary>
        public static void ApplyToggleStyle(ToggleButton toggle, bool isOn)
        {
            toggle.Width = 36;
            toggle.Height = 20;
            toggle.Background = isOn ? Success : TextTertiary;
            toggle.BorderThickness = new Thickness(0);
            toggle.Cursor = System.Windows.Input.Cursors.Hand;
        }

        /// <summary>
        /// Create a section header text block.
        /// </summary>
        public static TextBlock CreateSectionHeader(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = FontSizeSectionHeader,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextSecondary,
                Margin = new Thickness(0, 0, 0, 12)
            };
        }

        /// <summary>
        /// Create a label text block.
        /// </summary>
        public static TextBlock CreateLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = FontSizeLabel,
                FontWeight = FontWeights.Medium,
                Foreground = TextPrimary,
                Margin = new Thickness(0, 0, 0, MarginLabel)
            };
        }

        /// <summary>
        /// Create a description text block.
        /// </summary>
        public static TextBlock CreateDescription(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = FontSizeDescription,
                Foreground = TextSecondary,
                TextWrapping = TextWrapping.Wrap
            };
        }
    }
}