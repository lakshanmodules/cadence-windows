using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Actor = Cadence.Core.Store.Actor;
using Event = Cadence.Core.Store.Event;
using StoreClass = Cadence.Core.Store.Store;

namespace Cadence.Core.Journal;

/// <summary>
/// Journal facade: append, read a day, rebuild a day.
/// The actor is supplied by the caller's role.
/// Matches macOS Cadence Journal.Journal.
/// </summary>
public sealed class Journal
{
    private readonly StoreClass _store;

    public Journal(StoreClass store)
    {
        _store = store;
    }

    /// <summary>
    /// Append an event through the store's single write path.
    /// Returns the event hash.
    /// </summary>
    public string Append(string day, DateTimeOffset occurredAt, Actor actor, string type,
        string payloadJson, EntryKind kind = EntryKind.Activity, EntryOrigin origin = EntryOrigin.Self)
    {
        return _store.AppendEvent(day, occurredAt, actor, type, payloadJson, kind, origin);
    }

    /// <summary>
    /// Read all events for a day, newest first.
    /// </summary>
    public List<Event> ReadDay(string day)
    {
        return _store.ReadLedger(day)
            .OrderByDescending(e => e.Seq)
            .ToList();
    }

    /// <summary>
    /// Check whether a day has been sealed.
    /// </summary>
    public bool IsSealed(string day)
    {
        var events = _store.ReadLedger(day);
        var lastSealOrReopen = events.LastOrDefault(e =>
            e.Type == EventPayload.DaySeal || e.Type == EventPayload.DayReopen);
        return lastSealOrReopen?.Type == EventPayload.DaySeal;
    }

    /// <summary>
    /// Get the seal event for a day, if any.
    /// </summary>
    public Event? GetSealEvent(string day)
    {
        return _store.ReadLedger(day).FirstOrDefault(e => e.Type == EventPayload.DaySeal);
    }

    /// <summary>
    /// Check for duplicate: same ticket, same kind, same day already exists.
    /// </summary>
    public bool HasDuplicate(string ticket, EntryKind kind, string day)
    {
        return _store.ReadLedger(day).Any(e =>
            e.Type == EventPayload.EntryCreated &&
            e.Kind == kind &&
            e.PayloadJson.Contains($"\"ticket\":\"{ticket}\"", StringComparison.OrdinalIgnoreCase));
    }
}
