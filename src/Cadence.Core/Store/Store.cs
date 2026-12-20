using System;
using System.Collections.Generic;
using Cadence.Core.Config;
using ConfigClass = Cadence.Core.Config.Config;

namespace Cadence.Core.Store;

/// <summary>
/// High-level store operations: append events, read by day, day mechanics.
/// Matches macOS Cadence Store.
/// </summary>
public sealed class Store : IDisposable
{
    private readonly SQLiteStore _store;
    private bool _disposed;
    private string? _configPath;

    public Store(string dbPath)
    {
        _store = new SQLiteStore(dbPath);

        // Load config from the same folder as the database
        var dir = System.IO.Path.GetDirectoryName(dbPath);
        _configPath = System.IO.Path.Combine(dir ?? string.Empty, "config.json");
        Config = ConfigStore.Load(_configPath, TimeZoneInfo.Local.Id).Config;
    }

    public void VacuumInto(string targetPath) => _store.VacuumInto(targetPath);

    public string AppendEvent(string day, DateTimeOffset occurredAt, Actor actor, string type, string payloadJson,
        EntryKind kind = EntryKind.Activity, EntryOrigin origin = EntryOrigin.Self)
    {
        return _store.AppendEvent(day, occurredAt, actor, type, payloadJson, kind, origin);
    }

    public List<Event> ReadLedger(string? day = null) => _store.ReadLedger(day);

    public string? GetHeadHash() => _store.GetHeadHash();

    public long EventCount() => _store.EventCount();

    public bool IsSealed(string day) => _store.IsSealed(day);

    public void Dispose()
    {
        if (!_disposed)
        {
            _store.Dispose();
            _disposed = true;
        }
    }

    /// <summary>
    /// Loaded configuration (ticket pattern, reminders, collectors, etc.).
    /// Matches macOS Cadence Config.
    /// </summary>
    public ConfigClass Config { get; private set; }

    /// <summary>
    /// Reload config from disk.
    /// </summary>
    public void ReloadConfig()
    {
        if (_configPath is not null)
            Config = ConfigStore.Load(_configPath, TimeZoneInfo.Local.Id).Config;
    }
}

/// <summary>
/// Clock abstraction — time source for the store.
/// Matches macOS Cadence Support.Clock.
/// </summary>
public static class Clock
{
    public static DateTimeOffset Now => DateTimeOffset.UtcNow;
}
