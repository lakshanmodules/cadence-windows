using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using Cadence.Core.Ledger;
using Cadence.Core.Store;

namespace Cadence.App.Panel
{
    /// <summary>
    /// Status menu model: tray icon context menu items and actions.
    /// </summary>
    public class StatusMenuModel : INotifyPropertyChanged
    {
        private readonly Store _store;
        private readonly PanelContent _panelContent;
        private ObservableCollection<MenuItem> _menuItems = new();
        private bool _isCaptureEnabled = true;

        public StatusMenuModel(Store store, PanelContent panelContent)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _panelContent = panelContent ?? throw new ArgumentNullException(nameof(panelContent));
            BuildMenu();
        }

        public ObservableCollection<MenuItem> MenuItems
        {
            get => _menuItems;
            set { _menuItems = value; OnPropertyChanged(); }
        }

        public bool IsCaptureEnabled
        {
            get => _isCaptureEnabled;
            set 
            { 
                _isCaptureEnabled = value; 
                OnPropertyChanged();
                UpdateCaptureMenuItem();
            }
        }

        /// <summary>
        /// Build the status menu items.
        /// </summary>
        private void BuildMenu()
        {
            var items = new ObservableCollection<MenuItem>();

            // Open Cadence
            var openItem = new MenuItem { Header = "Open Cadence" };
            openItem.Click += (s, e) => OpenApp();
            items.Add(openItem);

            // Show Panel
            var panelItem = new MenuItem { Header = "Show Panel" };
            panelItem.Click += (s, e) => ShowPanel();
            items.Add(panelItem);

            items.Add(new Separator());

            // Capture toggle
            var captureItem = new MenuItem { Header = "Capture Enabled" };
            captureItem.IsCheckable = true;
            captureItem.IsChecked = IsCaptureEnabled;
            captureItem.Click += (s, e) => ToggleCapture();
            items.Add(captureItem);

            items.Add(new Separator());

            // Today's plan
            var planItem = new MenuItem { Header = "Today's Plan" };
            planItem.Click += (s, e) => ShowPlan();
            items.Add(planItem);

            // Recent entries
            var entriesItem = new MenuItem { Header = "Recent Entries" };
            entriesItem.Click += (s, e) => ShowEntries();
            items.Add(entriesItem);

            items.Add(new Separator());

            // Settings
            var settingsItem = new MenuItem { Header = "Settings" };
            settingsItem.Click += (s, e) => OpenSettings();
            items.Add(settingsItem);

            // Quit
            var quitItem = new MenuItem { Header = "Quit Cadence" };
            quitItem.Click += (s, e) => QuitApp();
            items.Add(quitItem);

            MenuItems = items;
        }

        private void UpdateCaptureMenuItem()
        {
            var captureItem = MenuItems.FirstOrDefault(m => m.Header?.ToString() == "Capture Enabled") as MenuItem;
            if (captureItem != null)
            {
                captureItem.IsChecked = IsCaptureEnabled;
            }
        }

        private void OpenApp()
        {
            try
            {
                var app = System.Windows.Application.Current;
                if (app?.MainWindow != null)
                {
                    app.MainWindow.Show();
                    app.MainWindow.WindowState = System.Windows.WindowState.Normal;
                    app.MainWindow.Activate();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to open app: {ex.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ShowPanel()
        {
            try
            {
                var app = System.Windows.Application.Current;
                if (app?.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.ShowPanel();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to show panel: {ex.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ToggleCapture()
        {
            IsCaptureEnabled = !IsCaptureEnabled;
            // Would update the capture controller
        }

        private void ShowPlan()
        {
            var tasks = _panelContent.PlanTasks;
            var planText = string.Join("\n", tasks.Select(t => $"{(t.Resolved ? "✓" : "○")} {t.Description}"));
            
            System.Windows.MessageBox.Show(
                string.IsNullOrEmpty(planText) ? "No tasks planned for today." : planText,
                "Today's Plan",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        private void ShowEntries()
        {
            var entries = _panelContent.RecentEntries;
            var entriesText = string.Join("\n", entries.Select(e => $"{e.OccurredAt:HH:mm} {e.Type}"));
            
            System.Windows.MessageBox.Show(
                string.IsNullOrEmpty(entriesText) ? "No entries logged today." : entriesText,
                "Recent Entries",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        private void OpenSettings()
        {
            try
            {
                var app = System.Windows.Application.Current;
                if (app?.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.NavigateTo("settings");
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to open settings: {ex.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void QuitApp()
        {
            var result = System.Windows.MessageBox.Show(
                "Are you sure you want to quit Cadence?",
                "Quit",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                System.Windows.Application.Current.Shutdown();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}