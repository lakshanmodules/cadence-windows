using System.Text.Json.Serialization;

namespace Cadence.Core.Store;

/// <summary>
/// A single immutable event in the hash-chained ledger. Matches macOS Cadence Store.Event.
/// Id is a ULID string; Hash and Prev are hex SHA-256; At is RFC 3339 ms UTC.
/// Day, Kind, Origin and PayloadJson are convenience fields populated from the store's
/// day/kind/origin columns and the Data column.
/// </summary>
public sealed record Event
{
    public long Seq { get; init; }
    public string Id { get; init; } = string.Empty; // ULID string
    public int V { get; init; } = 1;
    public string At { get; init; } = string.Empty; // RFC 3339 ms UTC
    public Actor Actor { get; init; } = new();
    public string Type { get; init; } = string.Empty;
    public string? Subject { get; init; }
    public string Day { get; init; } = string.Empty;
    public EntryKind Kind { get; init; } = EntryKind.Activity;
    public EntryOrigin Origin { get; init; } = EntryOrigin.Self;
    public string Data { get; init; } = string.Empty; // canonical JSON
    public string DataDigest { get; init; } = string.Empty; // hex SHA-256 of Data
    public string Prev { get; init; } = string.Empty; // hex SHA-256 of previous event hash
    public string Hash { get; init; } = string.Empty; // hex SHA-256 of this event

    /// <summary>Alias for Data, kept for compatibility with code that reads PayloadJson.</summary>
    public string PayloadJson { get => Data; init => Data = value; }
}
