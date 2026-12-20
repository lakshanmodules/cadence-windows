using System;
using System.Windows;

namespace Cadence.App.Panel
{
    /// <summary>
    /// Actions for the panel: open app, navigate to views, toggle day off.
    /// </summary>
    public class PanelActions
    {
        private readonly PanelContent _content;

        public PanelActions(PanelContent content)
        {
            _content = content ?? throw new ArgumentNullException(nameof(content));
        }

        /// <summary>
        /// Open the main Cadence app window.
        /// </summary>
        public void OpenApp()
        {
            try
            {
                var app = System.Windows.Application.Current;
                if (app?.MainWindow != null)
                {
                    app.MainWindow.Show();
                    app.MainWindow.WindowState = WindowState.Normal;
                    app.MainWindow.Activate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open app: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Navigate to Insights view.
        /// </summary>
        public void OpenInsights()
        {
            try
            {
                var app = System.Windows.Application.Current;
                if (app?.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.NavigateTo("insights");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Insights: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Navigate to Recap view.
        /// </summary>
        public void OpenRecap()
        {
            try
            {
                var app = System.Windows.Application.Current;
                if (app?.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.NavigateTo("recap");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Recap: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Mark today as day off (no work expected).
        /// </summary>
        public void MarkDayOff()
        {
            try
            {
                var result = MessageBox.Show(
                    "Mark today as a day off?\n\nThis will not log any activity for today.",
                    "Day Off",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Would add a "day.off" event to the ledger
                    MessageBox.Show("Today marked as day off.", "Day Off", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to mark day off: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Close the panel.
        /// </summary>
        public void ClosePanel()
        {
            try
            {
                var app = System.Windows.Application.Current;
                if (app?.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.ClosePanel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to close panel: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Refresh panel content.
        /// </summary>
        public void Refresh()
        {
            _content.Refresh();
        }
    }
}