using System;
using System.Windows;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using Cadence.App.State;
using Cadence.Core.Day;
using Cadence.Core.Model;

namespace Cadence.App;

/// <summary>
/// Controller for the capture bar floating window.
/// Opens with Ctrl+Alt+L from any application.
/// Matches macOS CadenceUI/Capture/CaptureBarController.swift.
/// </summary>
public sealed class CaptureBarController : IDisposable
{
    private Window? _captureWindow;
    private CaptureBarView? _captureBar;
    private AppState _state;
    private HwndSource? _hwndSource;
    private const int HOTKEY_ID = 9999;

    // Keyboard shortcut constants
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint VK_L = 0x4C;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public CaptureBarController(AppState state)
    {
        _state = state;
    }

    /// <summary>
    /// Register the capture bar hotkey on the main window's message loop.
    /// </summary>
    public void Register(IntPtr hwnd)
    {
        _hwndSource = (HwndSource?)HwndSource.FromHwnd(hwnd);
        if (_hwndSource == null) return;

        _hwndSource.AddHook(WndProc);
        RegisterHotKey(hwnd, HOTKEY_ID, MOD_CONTROL | MOD_ALT, VK_L);
    }

    /// <summary>
    /// Handle window messages for the hotkey.
    /// </summary>
    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        const int WM_HOTKEY = 0x0312;
        if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
        {
            ShowCaptureBar();
            handled = true;
        }
        return IntPtr.Zero;
    }

    /// <summary>
    /// Show the capture bar as a floating window.
    /// </summary>
    private void ShowCaptureBar()
    {
        if (_captureWindow == null)
        {
            _captureBar = new CaptureBarView();
            _captureBar.Accepted += OnCaptureAccepted;
            _captureBar.Dismissed += OnCaptureDismissed;

            _captureWindow = new Window
            {
                Content = _captureBar,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.Transparent,
                Topmost = true,
                ShowInTaskbar = false,
                Width = 400,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
            };
        }

        _captureWindow.Show();
        _captureWindow.Activate();
    }

    private async void OnCaptureAccepted()
    {
        if (_captureBar == null) return;

        var text = _captureBar.CaptureText;
        if (string.IsNullOrWhiteSpace(text))
        {
            // Show empty line message
            _captureBar.ShowEmptyLineMessage();
            return;
        }

        // Save the capture through AppWriter
        try
        {
            await _state.Apply("log", new Dictionary<string, object?>
            {
                ["text"] = text,
                ["day"] = Cadence.Core.Time.LocalDate.Today(),
                ["occurredAt"] = DateTimeOffset.UtcNow,
            });

            // Close the capture bar on success
            _captureWindow?.Hide();
        }
        catch (Exception)
        {
            // On failure, stay open and show copy option
            _captureBar.ShowCopyOption();
        }
    }

    private void OnCaptureDismissed()
    {
        _captureWindow?.Hide();
    }

    public void Dispose()
    {
        if (_captureWindow != null)
        {
            var helper = new WindowInteropHelper(_captureWindow);
            UnregisterHotKey(helper.Handle, HOTKEY_ID);
            _captureWindow.Close();
        }
        _hwndSource?.RemoveHook(WndProc);
    }
}