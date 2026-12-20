using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Cadence.Core.Day;

/// <summary>
/// Why the store could not be read. Matches macOS Cadence StoreFailure.
/// </summary>
public sealed class StoreFailure
{
    public string Message { get; init; } = string.Empty;
    public Exception? Exception { get; init; }

    public StoreFailure() { }
    public StoreFailure(string message, Exception? exception = null)
    {
        Message = message;
        Exception = exception;
    }

    public override string ToString() => Message;
}

/// <summary>
/// The result of loading a day's state from the store.
/// Matches macOS Cadence DayLoad — a discriminated union modeled as records.
/// </summary>
public abstract record DayLoad
{
    public sealed record Loading : DayLoad;
    public sealed record Loaded(DayStory Story) : DayLoad;
    public sealed record Failed(StoreFailure Failure) : DayLoad;
}

/// <summary>
/// Loads a day's state from the store. Matches macOS Cadence DayLoading protocol.
/// </summary>
public interface IDayLoading
{
    DayLoad Load();
}

/// <summary>
/// Today's state for the dot and the Pocket, published with change notification.
/// Reloads on a background thread; burst requests collapse into one read.
/// Matches macOS Cadence DayModel.
/// </summary>
public sealed class DayModel : INotifyPropertyChanged
{
    private readonly IDayLoading _loader;
    private bool _reading;
    private bool _requestedAgain;

    private DayLoad _load = new DayLoad.Loading();
    private int _reads;
    private TaskCompletionSource<bool> _loadCompleted = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public DayModel(IDayLoading loader)
    {
        _loader = loader ?? throw new ArgumentNullException(nameof(loader));
    }

    /// <summary>The day, or nil while nothing has been read and after a failed read.</summary>
    public DayStory? State
    {
        get => _load is DayLoad.Loaded loaded ? loaded.Story : null;
    }

    /// <summary>Why the store could not be read, or nil.</summary>
    public StoreFailure? Failure
    {
        get => _load is DayLoad.Failed failed ? failed.Failure : null;
    }

    /// <summary>Counts finished reads, so a caller can wait for the read after its write.</summary>
    public int Reads
    {
        get => _reads;
        private set
        {
            if (_reads != value)
            {
                _reads = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>Whether a load is in progress.</summary>
    public bool IsLoading => _load is DayLoad.Loading;

    /// <summary>Completes when the current load finishes (loaded or failed). For test synchronization.</summary>
    public Task LoadCompleted => _loadCompleted.Task;

    /// <summary>Reads the store again. Returns at once.</summary>
    public void Reload()
    {
        if (_reading)
        {
            _requestedAgain = true;
            return;
        }
        _reading = true;
        _loadCompleted = new TaskCompletionSource<bool>();
        Publish();
    }

    private void Publish()
    {
        try
        {
            do
            {
                _requestedAgain = false;
                _load = _loader.Load();
                Reads++;
                _loadCompleted.TrySetResult(true);
            }
            while (_requestedAgain);
        }
        finally
        {
            _reading = false;
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}