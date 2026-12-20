namespace Cadence.Core.Store;

/// <summary>
/// A detected change in the store — which day changed, the new event id and when.
/// Matches macOS Cadence Store.StoreChange.
/// </summary>
public sealed record StoreChange
{
    public string Day { get; init; } = string.Empty;
    public ulong EventId { get; init; }
    public DateTimeOffset OccurredAt { get; init; }
}

/// <summary>
/// Subscribes to store changes.
/// Matches macOS Cadence Store.StoreObserver / IStoreObserver.
/// </summary>
public interface IStoreObserver
{
    void OnChange(StoreChange change);
}
