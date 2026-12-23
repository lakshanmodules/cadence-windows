using System;

namespace Cadence.App;

/// <summary>
/// Where each surface is opened from. The panel, the status menu, notifications
/// and the window all call through here.
/// Matches macOS CadenceApp.Surfaces.
/// </summary>
public sealed class Surfaces
{
    public Action<string>? OpenWindow { get; set; }
    public Action? OpenPlanSheet { get; set; }
    public Action? OpenWrapUp { get; set; }
    public Action? WrapUpPrevious { get; set; }
    public Action<DateTime>? WrapUpDay { get; set; }
    public Action? OpenRecap { get; set; }
    public Action<string>? OpenSettings { get; set; }
    public Action? OpenCapture { get; set; }
}

/// <summary>
/// Everyone who rereads when the store changes.
/// Matches macOS CadenceApp.StoreChanges.
/// </summary>
public sealed class StoreChanges
{
    private readonly List<Action> _readers = new();

    public void Add(Action reader) => _readers.Add(reader);

    public void Changed()
    {
        foreach (var reader in _readers)
            reader();
    }
}
