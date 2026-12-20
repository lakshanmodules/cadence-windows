using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cadence.Core.Day;
using Cadence.Core.Journal;
using Cadence.Core.Store;
using Cadence.Core.Time;

namespace Cadence.App.State;

/// <summary>
/// The one model every surface reads and acts through.
/// Matches macOS Cadence Store.AppState.
/// </summary>
public sealed class AppState : INotifyPropertyChanged
{
    private readonly Store _store;
    private readonly Journal _journal;
    private readonly AppWriter _writer;

    private DayStory _story;
    private bool _discreetMode;
    private bool _tempoEnabled = true;
    private bool _notificationsEnabled = true;
    private bool _issueBannerVisible;
    private string? _issueMessage;
    private string? _pendingTickTaskId;

    public event PropertyChangedEventHandler? PropertyChanged;

    public AppState(Store store, AppWriter writer)
    {
        _store = store;
        _writer = writer;
        _journal = new Journal(store);

        var today = Cadence.Core.Time.LocalDate.TodayIn(TimeZoneInfo.Local);
        var context = DayContextReader.Read(_store, today, DateTimeOffset.UtcNow);
        var input = context.StoryInput(DateTimeOffset.UtcNow);
        _story = new DayStory(input);
    }

    /// <summary>
    /// The current day story (what the day looks like).
    /// </summary>
    public DayStory Story
    {
        get => _story;
        private set => Set(ref _story, value);
    }

    /// <summary>
    /// Whether discreet mode is active (titles hidden, ring-only mark).
    /// </summary>
    public bool DiscreetMode
    {
        get => _discreetMode;
        set => Set(ref _discreetMode, value);
    }

    /// <summary>
    /// Whether Tempo is enabled in the panel header.
    /// </summary>
    public bool TempoEnabled
    {
        get => _tempoEnabled;
        set => Set(ref _tempoEnabled, value);
    }

    /// <summary>
    /// Whether notifications are enabled.
    /// </summary>
    public bool NotificationsEnabled
    {
        get => _notificationsEnabled;
        set => Set(ref _notificationsEnabled, value);
    }

    /// <summary>
    /// Whether the issue banner is visible.
    /// </summary>
    public bool IssueBannerVisible
    {
        get => _issueBannerVisible;
        private set => Set(ref _issueBannerVisible, value);
    }

    /// <summary>
    /// The issue message to display.
    /// </summary>
    public string? IssueMessage
    {
        get => _issueMessage;
        private set => Set(ref _issueMessage, value);
    }

    /// <summary>
    /// The task currently in the 4-second undo hold window.
    /// </summary>
    public string? PendingTickTaskId
    {
        get => _pendingTickTaskId;
        private set => Set(ref _pendingTickTaskId, value);
    }

    public Store Store => _store;
    public AppWriter Writer => _writer;

    /// <summary>
    /// Apply an action through the writer, then reload the day state.
    /// This is the single write path - all surfaces go through here.
    /// </summary>
    public async System.Threading.Tasks.Task Apply(string action, IDictionary<string, object?> parameters)
    {
        try
        {
            var result = await _writer.Apply(action, parameters);
            await ReloadAsync();
        }
        catch (Cadence.Core.Support.CadenceError ex)
        {
            IssueMessage = ex.Message;
            IssueBannerVisible = true;
            throw;
        }
    }

    /// <summary>
    /// Reload the day state from the store.
    /// </summary>
    public async System.Threading.Tasks.Task ReloadAsync()
    {
        var today = Cadence.Core.Time.LocalDate.TodayIn(TimeZoneInfo.Local);
        var context = DayContextReader.Read(_store, today, DateTimeOffset.UtcNow);
        var input = context.StoryInput(DateTimeOffset.UtcNow);
        Story = new DayStory(input);
    }

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
