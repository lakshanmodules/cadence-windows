using System;
using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using Media = System.Windows.Media;

namespace Cadence.App.Tests;

/// <summary>
/// Runs WPF work on a single dedicated STA thread. WPF controls require an STA
/// apartment and have thread affinity, so every view construction is marshalled
/// here. The design-token resource dictionary is loaded once into
/// <see cref="Application.Current"/> so StaticResource keys resolve.
/// </summary>
internal static class WpfSta
{
    private static readonly BlockingCollection<Action> _queue = new();
    private static readonly Thread _thread;
    private static Application? _app;
    private static readonly object _appLock = new();

    static WpfSta()
    {
        _thread = new Thread(Pump)
        {
            IsBackground = true,
            Name = "Cadence-WpfSta",
        };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
    }

    private static void Pump()
    {
        foreach (var action in _queue.GetConsumingEnumerable())
            action();
    }

    /// <summary>Runs <paramref name="action"/> on the STA thread and rethrows any exception.</summary>
    public static void Run(Action action)
    {
        Exception? error = null;
        using var done = new ManualResetEventSlim(false);
        _queue.Add(() =>
        {
            try { action(); }
            catch (Exception ex) { error = ex; }
            finally { done.Set(); }
        });
        done.Wait();
        if (error != null)
            ExceptionDispatchInfo.Capture(error).Throw();
    }

    /// <summary>
    /// Ensures an <see cref="Application"/> exists with the Cadence design tokens merged in.
    /// Must be called on the STA thread.
    /// </summary>
    internal static void EnsureApplication()
    {
        lock (_appLock)
        {
            if (Application.Current != null)
            {
                _app = Application.Current;
                return;
            }

            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            _app = app;
            app.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/Cadence;component/Tokens/TokenSheet.xaml", UriKind.Absolute),
            });
            // App.xaml-specific brushes referenced by store-based screens (SetRangeButton etc.)
            app.Resources["AccentColor"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x0A, 0x84, 0xFF));
            app.Resources["AccentSecondary"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x32, 0xD7, 0x4B));
            app.Resources["TextPrimary"] = new Media.SolidColorBrush(Media.Color.FromRgb(0xFF, 0xFF, 0xFF));
            app.Resources["TextSecondary"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x8E, 0x8E, 0x93));
            app.Resources["Accent"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x0A, 0x84, 0xFF));
            app.Resources["Background"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x1C, 0x1C, 0x1E));
            app.Resources["Border"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x3A, 0x3A, 0x3C));
            app.Resources["PanelBackground"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x1C, 0x1C, 0x1E));
            app.Resources["Surface"] = new Media.SolidColorBrush(Media.Color.FromRgb(0x2C, 0x2C, 0x2E));
            app.Resources["SystemFont"] = new System.Windows.Media.FontFamily("Segoe UI");
            app.Resources["MonoFont"] = new System.Windows.Media.FontFamily("Geist Mono");
        }
    }
}