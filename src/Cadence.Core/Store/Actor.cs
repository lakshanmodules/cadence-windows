namespace Cadence.Core.Store;

/// <summary>
/// Who performed an action — recorded on every event. Matches macOS Cadence Store.Actor.
/// Id: app, cli, mcp, hook, collector:<name>, import:<name>. Type: app, cli, mcp, hook, collector, import.
/// </summary>
public sealed record Actor
{
    public string Id { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string? Name { get; init; }
}
