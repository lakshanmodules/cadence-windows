using System;
using System.Drawing;
using System.Windows.Forms;
using Cadence.Core.Day;
using DayState = Cadence.Core.Day.DayStory.DayState;
using Cadence.Core.Mark;
using Cadence.Core.Store;
using Cadence.App.Mark;
using WmfTimer = System.Windows.Forms.Timer;

namespace Cadence.App;

/// <summary>
/// Status item controller — the Windows system tray equivalent of the macOS menu bar item.
/// Shows the real mark (drawn from day state), a right-click menu with seven entries
/// plus a day-off submenu, hover tooltip with the day's sentence, and mark motion
/// (water rise, crossfade, seal, breathe).
/// Matches macOS CadenceApp.StatusItem.
/// </summary>
public sealed class StatusItemController : IDisposable
{
    private NotifyIcon? _trayIcon;
    private ContextMenuStrip? _trayMenu;
    private ToolStripMenuItem? _pauseMenuItem;
    private ToolStripMenuItem? _dayOffMenuItem;
    private WmfTimer? _animationTimer;
    private double _animationPhase;

    public event Action? OpenMainWindowRequested;
    public event Action? OpenSettingsRequested;
    public event Action? ExitRequested;
    public event Action? OpenInsightsRequested;
    public event Action? OpenRecapRequested;
    public event Action? ToggleCaptureRequested;
    public event Action<DayState>? DayOffSelected; // Leave, Sick, Holiday, Weekend

    public void Create()
    {
        _trayMenu = new ContextMenuStrip();

        // Seven entries
        _trayMenu.Items.Add("Open Cadence", null, (s, e) => OpenMainWindowRequested?.Invoke());
        _trayMenu.Items.Add("Insights", null, (s, e) => OpenInsightsRequested?.Invoke());
        _trayMenu.Items.Add("Recap", null, (s, e) => OpenRecapRequested?.Invoke());

        // Day-off submenu
        _dayOffMenuItem = new ToolStripMenuItem("Day off");
        _dayOffMenuItem.DropDownItems.Add("Leave", null, (s, e) => DayOffSelected?.Invoke(DayState.Leave));
        _dayOffMenuItem.DropDownItems.Add("Sick", null, (s, e) => DayOffSelected?.Invoke(DayState.Sick));
        _dayOffMenuItem.DropDownItems.Add("Holiday", null, (s, e) => DayOffSelected?.Invoke(DayState.Holiday));
        _dayOffMenuItem.DropDownItems.Add("Weekend", null, (s, e) => DayOffSelected?.Invoke(DayState.Weekend));
        _trayMenu.Items.Add(_dayOffMenuItem);

        // Pause/resume
        _pauseMenuItem = new ToolStripMenuItem("Resume capture", null, (s, e) => ToggleCaptureRequested?.Invoke());
        _trayMenu.Items.Add(_pauseMenuItem);

        _trayMenu.Items.Add("-");
        _trayMenu.Items.Add("Settings", null, (s, e) => OpenSettingsRequested?.Invoke());
        _trayMenu.Items.Add("Exit", null, (s, e) => ExitRequested?.Invoke());

        _trayIcon = new NotifyIcon
        {
            Text = "Cadence",
            Icon = MarkRenderer.ToIcon(MarkRenderer.Render(Cadence.Core.Mark.MarkForm.FromState(DayState.NothingLogged))),
            Visible = true,
            ContextMenuStrip = _trayMenu,
        };

        _trayIcon.DoubleClick += (s, e) => OpenMainWindowRequested?.Invoke();
        _trayIcon.MouseMove += (s, e) => UpdateTooltip();

        // Animation timer for mark motion (water rise, crossfade, seal, breathe)
        _animationTimer = new WmfTimer { Interval = 40 }; // ~25 fps
        _animationTimer.Tick += (s, e) =>
        {
            _animationPhase += 0.1;
            if (_animationPhase > Math.PI * 2) _animationPhase -= Math.PI * 2;
            // Re-render is handled by the caller calling UpdateMark periodically
        };
        _animationTimer.Start();
    }

    /// <summary>
    /// Update the tray icon from the current day state. Call whenever the day state changes.
    /// </summary>
    public void UpdateMark(DayState state, bool discreet = false, bool highContrast = false)
    {
        if (_trayIcon == null) return;

        var specimen = MarkSpecimens.For(state);
        var form = new Cadence.Core.Mark.MarkForm
        {
            Water = specimen.Channel(MarkChannel.Water),
            Ring = specimen.Channel(MarkChannel.Ring),
            Arcs = specimen.Channel(MarkChannel.Arcs),
            Centre = specimen.Channel(MarkChannel.Centre),
            Disc = specimen.Channel(MarkChannel.Disc),
            ColourRole = specimen.ColourRole,
            Discreet = discreet,
            HighContrast = highContrast,
        };

        // Apply subtle animation: breathe on ring opacity
        if (!discreet)
        {
            var breath = 0.9 + 0.1 * Math.Sin(_animationPhase);
            var ringVal = Math.Min(1.0, form.Ring * breath);
            form = new Cadence.Core.Mark.MarkForm
            {
                Water = form.Water,
                Ring = ringVal,
                Arcs = form.Arcs,
                Centre = form.Centre,
                Disc = form.Disc,
                ColourRole = form.ColourRole,
                Discreet = form.Discreet,
                HighContrast = form.HighContrast,
            };
        }

        var bitmap = MarkRenderer.Render(form, GetDpiScale());
        _trayIcon.Icon = MarkRenderer.ToIcon(bitmap);
        UpdateTooltip(state);
    }

    private void UpdateTooltip(DayState? state = null)
    {
        if (_trayIcon == null) return;
        var sentence = state switch
        {
            DayState.Sealed => "Day sealed — everything accounted for.",
            DayState.WrapUpDue => "Time to wrap up.",
            DayState.Paused => "Capture paused.",
            DayState.StoreProblem => "Cadence needs attention.",
            _ => "Cadence — click to open.",
        };
        _trayIcon.Text = sentence;
        _trayIcon.BalloonTipTitle = "Cadence";
        _trayIcon.BalloonTipText = sentence;
    }

    public void SetPaused(bool isPaused)
    {
        if (_pauseMenuItem != null)
            _pauseMenuItem.Text = isPaused ? "Resume capture" : "Pause capture";
    }

    public void SetDayOffVisible(bool visible)
    {
        if (_dayOffMenuItem != null)
            _dayOffMenuItem.Visible = visible;
    }

    public void ShowBalloonTip(string title, string body, int timeoutMilliseconds = 5000)
    {
        try
        {
            if (_trayIcon != null)
                _trayIcon.ShowBalloonTip(timeoutMilliseconds, title, body, ToolTipIcon.Info);
        }
        catch { /* best effort — notifications are optional */ }
    }

    private static double GetDpiScale()
    {
        try
        {
            using var g = Graphics.FromHwnd(IntPtr.Zero);
            return g.DpiX / 96.0;
        }
        catch { return 1.0; }
    }

    public void Dispose()
    {
        _animationTimer?.Dispose();
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        _trayMenu?.Dispose();
    }
}
