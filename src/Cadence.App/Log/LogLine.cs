using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Cadence.Core.Ledger;

namespace Cadence.App.Log
{
    /// <summary>
    /// Renders a single log entry line with time, family color, title, ticket, and origin.
    /// </summary>
    public class LogLine
    {
        private readonly LedgerEvent _event;
        private readonly string _time;
        private readonly string _title;
        private readonly string _ticket;
        private readonly string _origin;
        private readonly Brush _familyColor;

        public LogLine(LedgerEvent evt)
        {
            _event = evt ?? throw new ArgumentNullException(nameof(evt));
            _time = evt.OccurredAt.ToString("HH:mm");
            _title = ExtractTitle(evt);
            _ticket = ExtractTicket(evt);
            _origin = evt.Origin ?? "self";
            _familyColor = GetFamilyColor(evt);
        }

        public string Time => _time;
        public string Title => _title;
        public string Ticket => _ticket;
        public string Origin => _origin;
        public Brush FamilyColor => _familyColor;

        private static string ExtractTitle(LedgerEvent e)
        {
            return e.Type switch
            {
                "merge" => "Merged pull request",
                "review" => "Code review",
                "initiative" => "Initiative update",
                "note" => "Note",
                "plan.add" => "Plan added",
                "task.resolve" => "Task resolved",
                "day.sealed" => "Day sealed",
                _ => FormatType(e.Type)
            };
        }

        private static string ExtractTicket(LedgerEvent e)
        {
            // Extract ticket reference from payload JSON
            // Simplified: would parse payload in full implementation
            return "";
        }

        private static Brush GetFamilyColor(LedgerEvent e)
        {
            var color = e.Type switch
            {
                "merge" => "#22C98A",      // Green for delivery
                "review" => "#5B93FF",     // Blue for reviews
                "initiative" => "#FF8438", // Orange for initiative
                "note" => "#8E8E93",       // Gray for notes
                _ => "#636366"             // Default gray
            };

            var brush = new SolidColorBrush();
            brush.Color = (Color)ColorConverter.ConvertFromString(color);
            return brush;
        }

        private static string FormatType(string type)
        {
            if (string.IsNullOrEmpty(type)) return "Unknown";
            
            // Convert "plan.add" to "Plan Add"
            var parts = type.Replace('.', ' ').Replace('_', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parts.Select(p => char.ToUpper(p[0]) + p.Substring(1)));
        }

        /// <summary>
        /// Create a UI element for this log line.
        /// </summary>
        public Border CreateElement()
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Time
            var timeText = new TextBlock
            {
                Text = _time,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                VerticalAlignment = VerticalAlignment.Center,
                Width = 40
            };
            Grid.SetColumn(timeText, 0);
            grid.Children.Add(timeText);

            // Family color dot
            var dot = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = _familyColor,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            Grid.SetColumn(dot, 1);
            grid.Children.Add(dot);

            // Title
            var titleText = new TextBlock
            {
                Text = _title,
                FontSize = 13,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetColumn(titleText, 2);
            grid.Children.Add(titleText);

            // Ticket
            if (!string.IsNullOrEmpty(_ticket))
            {
                var ticketText = new TextBlock
                {
                    Text = _ticket,
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 8, 0)
                };
                Grid.SetColumn(ticketText, 3);
                grid.Children.Add(ticketText);
            }

            // Origin
            var originText = new TextBlock
            {
                Text = _origin,
                FontSize = 10,
                Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(originText, 4);
            grid.Children.Add(originText);

            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x2C, 0x2C, 0x2E)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(0, 0, 0, 1),
                Child = grid
            };

            return border;
        }
    }
}