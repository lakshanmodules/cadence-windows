using System;
using System.Collections.Generic;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Event = Cadence.Core.Store.Event;

namespace Cadence.Core.Store;

/// <summary>
/// The projection reads, in one place.
/// Matches macOS Cadence Store.StoreReader.
/// </summary>
public static class StoreReader
{
    /// <summary>
    /// Read all entries for a day, newest first.
    /// </summary>
    public static List<Model.Entry> ReadEntries(Store store, string day)
    {
        var entries = new List<Model.Entry>();
        var events = store.ReadLedger(day);

        foreach (var ev in events.Where(e => e.Type == "entry.created"))
        {
            var payload = Cadence.Core.CanonicalJson.Deserialize<System.Text.Json.JsonElement>(ev.PayloadJson);
            var title = payload.TryGetProperty("title", out var t) ? t.GetString() ?? string.Empty : string.Empty;
            var kindStr = payload.TryGetProperty("kind", out var k) ? k.GetString() : "activity";
            var kind = Cadence.Core.EntryKind.Activity;
            if (System.Enum.TryParse<Cadence.Core.EntryKind>(kindStr, out var parsedKind))
                kind = parsedKind;

            entries.Add(new Model.Entry
            {
                Id = ev.Id,
                Day = ev.Day,
                OccurredAt = System.DateTimeOffset.Parse(ev.At),
                Origin = ev.Origin,
                Kind = kind,
                Description = title,
                Status = Cadence.Core.EntryStatus.Accepted,
            });
        }

        return entries;
    }

    /// <summary>
    /// Read all plan tasks for a day, in plan order.
    /// </summary>
    public static List<Model.PlanTask> ReadPlanTasks(Store store, string day)
    {
        var tasks = new List<Model.PlanTask>();
        var events = store.ReadLedger(day);

        foreach (var ev in events.Where(e => e.Type == "plan.add"))
        {
            var payload = Cadence.Core.CanonicalJson.Deserialize<System.Text.Json.JsonElement>(ev.PayloadJson);
            var description = payload.TryGetProperty("description", out var d) ? d.GetString() ?? string.Empty : string.Empty;
            var ticket = payload.TryGetProperty("ticket", out var tk) && tk.ValueKind != System.Text.Json.JsonValueKind.Null
                ? tk.GetString() : null;

            tasks.Add(new Model.PlanTask
            {
                Id = ev.Id,
                Day = day,
                Description = description,
                Ticket = ticket,
                Status = "open",
            });
        }

        return tasks;
    }
}
