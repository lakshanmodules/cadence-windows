using System;
using System.Collections.Generic;
using System.Linq;
using Event = Cadence.Core.Store.Event;

namespace Cadence.Core.Ledger;

/// <summary>
/// Event payload types for ledger events.
/// Matches macOS Cadence Ledger.EventPayload.
///
/// Twenty event types, each with a payload struct. AllTypes is the single
/// source of truth for the event vocabulary — every writer takes its type
/// from this set, and a CI check fails on any type string literal outside it.
/// </summary>
public static class EventPayload
{
    // ── Twenty event types ──────────────────────────────────────────────

    public const string EntryCreated = "entry.created";
    public const string EntryEdited = "entry.edited";
    public const string PlanAdd = "plan.add";
    public const string PlanCommit = "plan.commit";
    public const string TaskResolve = "task.resolve";
    public const string TaskMove = "task.move";
    public const string TaskSlip = "task.slip";
    public const string TaskDrop = "task.drop";
    public const string DaySeal = "day.seal";
    public const string DayReopen = "day.reopen";
    public const string DayDeclare = "day.declare";
    public const string StatusSet = "status.set";
    public const string WitnessCheckpoint = "witness.checkpoint";
    public const string GenAISession = "genai.session";
    public const string GenAIUsage = "genai.usage";
    public const string PresenceSpan = "presence.span";
    public const string CollectorItem = "collector.item";
    public const string HookItem = "hook.item";
    public const string ImportItem = "import.item";
    public const string Standup = "standup";

    /// <summary>
    /// All twenty event types — the single source of truth for the vocabulary.
    /// </summary>
    public static readonly IReadOnlySet<string> AllTypes = new HashSet<string>
    {
        EntryCreated,
        EntryEdited,
        PlanAdd,
        PlanCommit,
        TaskResolve,
        TaskMove,
        TaskSlip,
        TaskDrop,
        DaySeal,
        DayReopen,
        DayDeclare,
        StatusSet,
        WitnessCheckpoint,
        GenAISession,
        GenAIUsage,
        PresenceSpan,
        CollectorItem,
        HookItem,
        ImportItem,
        Standup,
    };

    // ── Payload structs (19) ────────────────────────────────────────────

    public sealed class ActivityLogged
    {
        public string Description { get; set; } = string.Empty;
        public string? Ticket { get; set; }
        public string? Time { get; set; }
        public string? Duration { get; set; }
        public string[] Tags { get; set; } = Array.Empty<string>();
        public string? SourceLink { get; set; }
    }

    public sealed class EntryEditedPayload
    {
        public string EntryId { get; set; } = string.Empty;
        public string? PreviousDescription { get; set; }
        public string? NewDescription { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class PlanTaskAdded
    {
        public string TaskId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Ticket { get; set; }
        public bool IsSelfInitiated { get; set; }
    }

    public sealed class PlanCommitted
    {
        public string Day { get; set; } = string.Empty;
        public string Focus { get; set; } = string.Empty;
        public int TaskCount { get; set; }
        public string[] TaskIds { get; set; } = Array.Empty<string>();
    }

    public sealed class TaskResolved
    {
        public string TaskId { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }

    public sealed class TaskMoved
    {
        public string TaskId { get; set; } = string.Empty;
        public string? FromDay { get; set; }
        public string? ToDay { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? ReasonNote { get; set; }
    }

    public sealed class DaySealed
    {
        public string Day { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }

    public sealed class DayReopened
    {
        public string Day { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }

    public sealed class DayDeclared
    {
        public string Day { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty; // e.g. "sick", "vacation"
    }

    public sealed class StatusSetPayload
    {
        public string EntityId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public sealed class WitnessCheckpointPayload
    {
        public string Day { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public sealed class GenAISessionPayload
    {
        public string SessionId { get; set; } = string.Empty;
        public string? Model { get; set; }
        public double? CostUsd { get; set; }
    }

    public sealed class GenAIUsagePayload
    {
        public string Day { get; set; } = string.Empty;
        public string Tool { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public sealed class PresenceSpanPayload
    {
        public string Day { get; set; } = string.Empty;
        public string StartAt { get; set; } = string.Empty;
        public string EndAt { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
    }

    public sealed class CollectorItemPayload
    {
        public string Collector { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string? Ticket { get; set; }
        public string? SourceLink { get; set; }
    }

    public sealed class HookItemPayload
    {
        public string Hook { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string? SourceLink { get; set; }
    }

    public sealed class ImportItemPayload
    {
        public string Importer { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string? SourceLink { get; set; }
    }

    public sealed class StandupPayload
    {
        public string Day { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string WitnessCode { get; set; } = string.Empty;
    }

    public sealed class TaskSlipped
    {
        public string TaskId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public sealed class TaskDropped
    {
        public string TaskId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    // ── Serialise / deserialise ─────────────────────────────────────────

    public static string Serialize<T>(T payload) => Cadence.Core.CanonicalJson.Serialize(payload);

    public static T? Deserialize<T>(string json) => Cadence.Core.CanonicalJson.Deserialize<T>(json);

    // ── PayloadReader: forward-compatible reader for unknown types ──────

    public sealed class PayloadReader
    {
        public string? Description { get; init; }
        public string? Ticket { get; init; }
        public string? TaskId { get; init; }
        public string? Day { get; init; }
        public string? Reason { get; init; }
        public string? Code { get; init; }
        public int? Count { get; init; }

        public static PayloadReader From(string json)
        {
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var root = doc.RootElement;
            return new PayloadReader
            {
                Description = root.TryGetProperty("description", out var d) ? d.GetString() : null,
                Ticket = root.TryGetProperty("ticket", out var t) ? t.GetString() : null,
                TaskId = root.TryGetProperty("task_id", out var tid) ? tid.GetString() : null,
                Day = root.TryGetProperty("day", out var day) ? day.GetString() : null,
                Reason = root.TryGetProperty("reason", out var r) ? r.GetString() : null,
                Code = root.TryGetProperty("code", out var c) ? c.GetString() : null,
                Count = root.TryGetProperty("count", out var cnt) ? cnt.GetInt32() : null,
            };
        }
    }

    // ── Source check helper: true if type is in the vocabulary ──────────

    public static bool IsKnownType(string type) => AllTypes.Contains(type);
}
