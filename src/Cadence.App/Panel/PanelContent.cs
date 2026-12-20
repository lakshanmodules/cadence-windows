using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Cadence.Core.Ledger;
using Cadence.Core.Model;
using Cadence.Core.Time;

namespace Cadence.App.Panel
{
    /// <summary>
    /// Panel content: today's plan, recent entries, quick actions.
    /// </summary>
    public class PanelContent : INotifyPropertyChanged
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;
        private ObservableCollection<PlanTask> _planTasks = new();
        private ObservableCollection<LedgerEvent> _recentEntries = new();

        public PanelContent(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
            Refresh();
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; OnPropertyChanged(); Refresh(); }
        }

        public ObservableCollection<PlanTask> PlanTasks
        {
            get => _planTasks;
            set { _planTasks = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlanCount)); OnPropertyChanged(nameof(CompletedCount)); }
        }

        public ObservableCollection<LedgerEvent> RecentEntries
        {
            get => _recentEntries;
            set { _recentEntries = value; OnPropertyChanged(); OnPropertyChanged(nameof(EntryCount)); }
        }

        public int PlanCount => PlanTasks.Count;
        public int CompletedCount => PlanTasks.Count(t => t.Resolved);
        public int EntryCount => RecentEntries.Count;

        /// <summary>
        /// Refresh panel content from the ledger.
        /// </summary>
        public void Refresh()
        {
            var events = _projector.GetEventsForDay(_currentDay);

            // Extract plan tasks
            PlanTasks = new ObservableCollection<PlanTask>(
                events
                    .Where(e => e.Type == "plan.add")
                    .Select(e => new PlanTask
                    {
                        Id = e.Id,
                        Description = ExtractDescription(e),
                        Resolved = false,
                        CreatedAt = e.OccurredAt,
                    })
                    .ToList()
            );

            // Recent entries (last 5)
            RecentEntries = new ObservableCollection<LedgerEvent>(
                events.OrderByDescending(e => e.OccurredAt).Take(5)
            );

            OnPropertyChanged(nameof(PlanCount));
            OnPropertyChanged(nameof(CompletedCount));
            OnPropertyChanged(nameof(EntryCount));
        }

        private static string ExtractDescription(LedgerEvent e)
        {
            return e.Type switch
            {
                "plan.add" => "Plan task",
                _ => e.Type.Replace('.', ' ').Replace('_', ' ')
            };
        }

        /// <summary>
        /// Create the panel header UI.
        /// </summary>
        public Border CreateHeader()
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Mark
            var mark = new Ellipse
            {
                Width = 28,
                Height = 28,
                Fill = new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(mark, 0);
            grid.Children.Add(mark);

            // Day label
            var dayLabel = new TextBlock
            {
                Text = $"{_currentDay.DayOfWeek} {_currentDay.Day} {_currentDay.Month}",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 0, 0)
            };
            Grid.SetColumn(dayLabel, 1);
            grid.Children.Add(dayLabel);

            // Close button
            var closeButton = new Button
            {
                Content = "✕",
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                FontSize = 14,
                Cursor = System.Windows.Input.Cursors.Hand,
                Padding = new Thickness(4)
            };
            Grid.SetColumn(closeButton, 2);
            grid.Children.Add(closeButton);

            return new Border
            {
                Child = grid,
                Margin = new Thickness(0, 0, 0, 12)
            };
        }

        /// <summary>
        /// Create the plan section UI.
        /// </summary>
        public StackPanel CreatePlanSection()
        {
            var panel = new StackPanel();

            // Section title
            panel.Children.Add(new TextBlock
            {
                Text = "Today's plan",
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                Margin = new Thickness(0, 0, 0, 8)
            });

            // Plan items
            foreach (var task in PlanTasks.Take(3))
            {
                var item = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C)),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(10, 8, 10, 8),
                    Margin = new Thickness(0, 0, 0, 6)
                };

                var itemGrid = new Grid();
                itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var checkbox = new CheckBox
                {
                    IsChecked = task.Resolved,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 8, 0)
                };
                Grid.SetColumn(checkbox, 0);
                itemGrid.Children.Add(checkbox);

                var label = new TextBlock
                {
                    Text = task.Description,
                    FontSize = 13,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(label, 1);
                itemGrid.Children.Add(label);

                item.Child = itemGrid;
                panel.Children.Add(item);
            }

            return panel;
        }

        /// <summary>
        /// Create the entries section UI.
        /// </summary>
        public StackPanel CreateEntriesSection()
        {
            var panel = new StackPanel();

            // Section title
            panel.Children.Add(new TextBlock
            {
                Text = "Entries",
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                Margin = new Thickness(0, 12, 0, 8)
            });

            // Entry items
            foreach (var entry in RecentEntries)
            {
                var item = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3C)),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(10, 8, 10, 8),
                    Margin = new Thickness(0, 0, 0, 6)
                };

                var itemGrid = new Grid();
                itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var time = new TextBlock
                {
                    Text = entry.OccurredAt.ToString("HH:mm"),
                    FontSize = 11,
                    FontFamily = new FontFamily("Cascadia Code, Consolas, monospace"),
                    Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                    VerticalAlignment = VerticalAlignment.Center,
                    Width = 40
                };
                Grid.SetColumn(time, 0);
                itemGrid.Children.Add(time);

                var desc = new TextBlock
                {
                    Text = ExtractDescription(entry),
                    FontSize = 13,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10, 0, 0, 0)
                };
                Grid.SetColumn(desc, 1);
                itemGrid.Children.Add(desc);

                item.Child = itemGrid;
                panel.Children.Add(item);
            }

            return panel;
        }

        /// <summary>
        /// Create the footer UI with action buttons.
        /// </summary>
        public StackPanel CreateFooter()
        {
            var panel = new StackPanel
            {
                Margin = new Thickness(0, 12, 0, 0)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var openButton = CreateFooterButton("Open Cadence");
            Grid.SetColumn(openButton, 0);
            grid.Children.Add(openButton);

            var insightsButton = CreateFooterButton("Insights");
            Grid.SetColumn(insightsButton, 1);
            grid.Children.Add(insightsButton);

            var recapButton = CreateFooterButton("Recap");
            Grid.SetColumn(recapButton, 2);
            grid.Children.Add(recapButton);

            panel.Children.Add(grid);

            // Hint
            panel.Children.Add(new TextBlock
            {
                Text = "Ctrl+Shift+C to log from anywhere",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(0x63, 0x63, 0x66)),
                Margin = new Thickness(0, 8, 0, 0)
            });

            return panel;
        }

        private Button CreateFooterButton(string text)
        {
            return new Button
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
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}