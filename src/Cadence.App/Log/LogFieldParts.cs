using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cadence.App.Log
{
    /// <summary>
    /// Log field UI components: input wrapper, hint text, label.
    /// </summary>
    public static class LogFieldParts
    {
        /// <summary>
        /// Create the log field container.
        /// </summary>
        public static Border CreateFieldContainer()
        {
            return new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x2C, 0x2C, 0x2E)),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(20),
                Child = new StackPanel()
            };
        }

        /// <summary>
        /// Create the field label.
        /// </summary>
        public static TextBlock CreateLabel(string text)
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
        /// Create the field sentence.
        /// </summary>
        public static TextBlock CreateSentence(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 15,
                FontWeight = FontWeights.Medium,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 12)
            };
        }

        /// <summary>
        /// Create the input wrapper.
        /// </summary>
        public static Border CreateInputWrapper(TextBox input)
        {
            return new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(8),
                Child = input
            };
        }

        /// <summary>
        /// Create the log input textbox.
        /// </summary>
        public static TextBox CreateInput(string placeholder)
        {
            return new TextBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = Brushes.White,
                FontFamily = new FontFamily("Cascadia Code, Consolas, monospace"),
                FontSize = 13,
                Padding = new Thickness(4, 0, 4, 0),
                Tag = placeholder // Use for watermark
            };
        }

        /// <summary>
        /// Create the hint text.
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

        /// <summary>
        /// Build the complete log field section.
        /// </summary>
        public static Border BuildLogField(string label, string sentence, string placeholder, string hint)
        {
            var container = CreateFieldContainer();
            var panel = (StackPanel)container.Child;

            panel.Children.Add(CreateLabel(label));
            panel.Children.Add(CreateSentence(sentence));

            var input = CreateInput(placeholder);
            panel.Children.Add(CreateInputWrapper(input));

            panel.Children.Add(CreateHint(hint));

            return container;
        }
    }
}