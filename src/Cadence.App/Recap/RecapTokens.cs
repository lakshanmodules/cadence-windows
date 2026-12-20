using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Cadence.App.Recap
{
    /// <summary>
    /// Design tokens for the Recap view: colors, typography, spacing.
    /// </summary>
    public static class RecapTokens
    {
        // Colors
        public static readonly Brush CardBackground = new SolidColorBrush(Color.FromRgb(0x2C, 0x2C, 0x2E));
        public static readonly Brush TextPrimary = Brushes.White;
        public static readonly Brush TextSecondary = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93));
        public static readonly Brush TextTertiary = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66));
        public static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF));
        public static readonly Brush Success = new SolidColorBrush(Color.FromRgb(0x32, 0xD7, 0x4B));
        public static readonly Brush Warning = new SolidColorBrush(Color.FromRgb(0xFF, 0x9F, 0x0A));
        public static readonly Brush Danger = new SolidColorBrush(Color.FromRgb(0xFF, 0x45, 0x3A));

        // Typography
        public static readonly FontFamily FontFamily = new FontFamily("Segoe UI, system-ui, -apple-system, sans-serif");
        public static readonly FontFamily FontFamilyMono = new FontFamily("Cascadia Code, Consolas, monospace");

        public const double FontSizeKicker = 11;
        public const double FontSizeHeadline = 28;
        public const double FontSizeSentence = 15;
        public const double FontSizeBody = 13;
        public const double FontSizeCaption = 11;

        // Spacing
        public const double PaddingCard = 20;
        public const double MarginSection = 16;
        public const double MarginItem = 8;
        public const double MarginSmall = 4;

        // Corner radius
        public const double RadiusCard = 12;
        public const double RadiusSmall = 6;
        public const double RadiusPill = 10;

        /// <summary>
        /// Create a kicker text style.
        /// </summary>
        public static System.Windows.Controls.TextBlock CreateKicker(string text)
        {
            return new System.Windows.Controls.TextBlock
            {
                Text = text,
                FontSize = FontSizeKicker,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextSecondary,
                Margin = new Thickness(0, 0, 0, MarginSmall)
            };
        }

        /// <summary>
        /// Create a headline text style.
        /// </summary>
        public static System.Windows.Controls.TextBlock CreateHeadline(string text)
        {
            return new System.Windows.Controls.TextBlock
            {
                Text = text,
                FontSize = FontSizeHeadline,
                FontWeight = FontWeights.Bold,
                Foreground = TextPrimary,
                Margin = new Thickness(0, 0, 0, MarginItem)
            };
        }

        /// <summary>
        /// Create a sentence text style.
        /// </summary>
        public static System.Windows.Controls.TextBlock CreateSentence(string text)
        {
            return new System.Windows.Controls.TextBlock
            {
                Text = text,
                FontSize = FontSizeSentence,
                FontWeight = FontWeights.Medium,
                Foreground = TextPrimary,
                Margin = new Thickness(0, 0, 0, MarginItem),
                TextWrapping = TextWrapping.Wrap
            };
        }

        /// <summary>
        /// Create a body text style.
        /// </summary>
        public static System.Windows.Controls.TextBlock CreateBody(string text)
        {
            return new System.Windows.Controls.TextBlock
            {
                Text = text,
                FontSize = FontSizeBody,
                Foreground = TextPrimary,
                Margin = new Thickness(0, 0, 0, MarginItem),
                TextWrapping = TextWrapping.Wrap
            };
        }

        /// <summary>
        /// Create a caption text style.
        /// </summary>
        public static System.Windows.Controls.TextBlock CreateCaption(string text)
        {
            return new System.Windows.Controls.TextBlock
            {
                Text = text,
                FontSize = FontSizeCaption,
                Foreground = TextTertiary,
                Margin = new Thickness(0, 0, 0, MarginSmall)
            };
        }

        /// <summary>
        /// Create a card container.
        /// </summary>
        public static Border CreateCard(UIElement content)
        {
            return new Border
            {
                Background = CardBackground,
                CornerRadius = new CornerRadius(RadiusCard),
                Padding = new Thickness(PaddingCard),
                Margin = new Thickness(0, 0, 0, MarginSection),
                Child = content
            };
        }
    }
}