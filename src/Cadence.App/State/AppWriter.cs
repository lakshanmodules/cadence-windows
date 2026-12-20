using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Threading.Tasks;
using Cadence.Core;
using Cadence.Core.Day;
using Cadence.Core.Hashing;
using Cadence.Core.Journal;
using Cadence.Core.Ledger;
using Cadence.Core.Model;
using Cadence.Core.Parse;
using Cadence.Core.Support;
using Cadence.Core.Store;
using Cadence.Core.Witness;
using Event = Cadence.Core.Store.Event;

namespace Cadence.App.State;

/// <summary>
/// Result of an AppWriter action.
/// </summary>
public enum WriteResult
{
    None,
    Entry,
    Task,
    Sealed,
    Reopened,
    Declared,
    Standup,
}

/// <summary>
/// The single write path for the Cadence app.
///
/// Every surface calls `await writer.Apply(action)` and then reloads the day state.
/// No surface shows an optimistic result — a surface never shows what the ledger refused.
///
/// The actor is set by the front end: app, cli, mcp, hook, collector:<name>, import:<name>.
/// </summary>
public sealed class AppWriter
{
    private readonly Store _store;
    private readonly Journal _journal;
    private readonly CaptureParser _parser = new();
    private readonly string _actorId;

    public AppWriter(Store store, string actorId = "app")
    {
        _store = store;
        _journal = new Journal(store);
        _actorId = actorId;
    }

    private Actor Actor => new Actor { Id = _actorId, Type = _actorId };

    // ── The eleven actions ──────────────────────────────────────────────

    public async Task<WriteResult> Log(string text, string day, DateTimeOffset occurredAt)
    {
        var candidate = _parser.Parse(text);

        var payload = EventPayload.Serialize(new Dictionary<string, object?>
        {
            ["title"] = candidate.Description,
            ["ticket"] = candidate.Ticket,
            ["time"] = candidate.Time,
            ["duration"] = candidate.Duration,
            ["tags"] = candidate.Tags,
            ["source_link"] = candidate.Tags.Count > 0 ? string.Join(",", candidate.Tags) : null,
        });

        var hash = _journal.Append(day, occurredAt, Actor, EventPayload.EntryCreated, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.Entry;
    }

    public async Task<WriteResult> PlanAdd(string description, string day, DateTimeOffset occurredAt,
        string? ticket = null, bool selfInitiated = true)
    {
        var payload = EventPayload.Serialize(new EventPayload.PlanTaskAdded
        {
            TaskId = Guid.NewGuid().ToString("N")[..12],
            Description = description,
            Ticket = ticket,
            IsSelfInitiated = selfInitiated,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.PlanAdd, payload,
            kind: EntryKind.PlanTask, origin: EntryOrigin.Self);

        return WriteResult.Task;
    }

    public async Task<WriteResult> PlanCommit(string day, string focus, List<string> taskIds,
        DateTimeOffset occurredAt)
    {
        var payload = EventPayload.Serialize(new EventPayload.PlanCommitted
        {
            Day = day,
            Focus = focus,
            TaskCount = taskIds.Count,
            TaskIds = taskIds.ToArray(),
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.PlanCommit, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.None;
    }

    public async Task<WriteResult> Resolve(string taskId, string day, DateTimeOffset occurredAt,
        string? reason = null)
    {
        var payload = EventPayload.Serialize(new EventPayload.TaskResolved
        {
            TaskId = taskId,
            Reason = reason,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.TaskResolve, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.None;
    }

    public async Task<WriteResult> Move(string taskId, string fromDay, string toDay,
        string reason, string? reasonNote, DateTimeOffset occurredAt)
    {
        var payload = EventPayload.Serialize(new EventPayload.TaskMoved
        {
            TaskId = taskId,
            FromDay = fromDay,
            ToDay = toDay,
            Reason = reason,
            ReasonNote = reasonNote,
        });

        _journal.Append(toDay, occurredAt, Actor, EventPayload.TaskMove, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.None;
    }

    public async Task<WriteResult> Seal(string day, DateTimeOffset occurredAt,
        string? reason = null)
    {
        // Check if already sealed
        if (_journal.IsSealed(day))
            throw new CadenceError("denied", $"Day {day} is already sealed.");

        var payload = EventPayload.Serialize(new EventPayload.DaySealed
        {
            Day = day,
            Reason = reason,
        });

        var hash = _journal.Append(day, occurredAt, Actor, EventPayload.DaySeal, payload,
            kind: EntryKind.DaySealed, origin: EntryOrigin.Self);

        // Write witness checkpoint
        var witnessCode = Witness.Generate(hash);
        var cpPayload = EventPayload.Serialize(new EventPayload.WitnessCheckpointPayload
        {
            Day = day,
            Code = witnessCode,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.WitnessCheckpoint, cpPayload,
            kind: EntryKind.DaySealed, origin: EntryOrigin.Self);

        return WriteResult.Sealed;
    }

    public async Task<WriteResult> Reopen(string day, DateTimeOffset occurredAt,
        string? reason = null)
    {
        if (!_journal.IsSealed(day))
            throw new CadenceError("denied", $"Day {day} is not sealed.");

        var payload = EventPayload.Serialize(new EventPayload.DayReopened
        {
            Day = day,
            Reason = reason,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.DayReopen, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.Reopened;
    }

    public async Task<WriteResult> Declare(string day, string label, DateTimeOffset occurredAt)
    {
        var payload = EventPayload.Serialize(new EventPayload.DayDeclared
        {
            Day = day,
            Label = label,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.DayDeclare, payload,
            kind: EntryKind.Leave, origin: EntryOrigin.Self);

        return WriteResult.Declared;
    }

    public async Task<WriteResult> SetStatus(string entityId, string status,
        string day, DateTimeOffset occurredAt)
    {
        var payload = EventPayload.Serialize(new EventPayload.StatusSetPayload
        {
            EntityId = entityId,
            Status = status,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.StatusSet, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.None;
    }

    public async Task<WriteResult> EditEntry(string entryId, string? newDescription,
        string day, DateTimeOffset occurredAt)
    {
        var payload = EventPayload.Serialize(new EventPayload.EntryEditedPayload
        {
            EntryId = entryId,
            NewDescription = newDescription,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.EntryEdited, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.Entry;
    }

    public async Task<WriteResult> Standup(string day, DateTimeOffset occurredAt)
    {
        var events = _journal.ReadDay(day);
        var sealEvent = _journal.GetSealEvent(day);
        string witnessCode = sealEvent != null ? Witness.Generate(sealEvent.Hash) : string.Empty;

        var entryCount = events.Count(e => e.Type == EventPayload.EntryCreated);
        var planCount = events.Count(e => e.Type == EventPayload.PlanAdd);
        var resolvedCount = events.Count(e => e.Type == EventPayload.TaskResolve);

        var text = $"Stand-up for {day}: {entryCount} entries logged, {planCount} tasks planned, {resolvedCount} resolved.{(witnessCode.Length > 0 ? $" Witness: {witnessCode}" : "")}";

        var payload = EventPayload.Serialize(new EventPayload.StandupPayload
        {
            Day = day,
            Text = text,
            WitnessCode = witnessCode,
        });

        _journal.Append(day, occurredAt, Actor, EventPayload.Standup, payload,
            kind: EntryKind.Activity, origin: EntryOrigin.Self);

        return WriteResult.Standup;
    }

    // ── Dispatch ────────────────────────────────────────────────────────

    public async Task<WriteResult> Apply(string action, IDictionary<string, object?> parameters)
    {
        return action switch
        {
            "log" => await Log(
                (string)parameters["text"]!,
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"]),
            "planAdd" => await PlanAdd(
                (string)parameters["description"]!,
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"],
                (string?)parameters["ticket"],
                (bool)(parameters["selfInitiated"] ?? true)),
            "planCommit" => await PlanCommit(
                (string)parameters["day"]!,
                (string)parameters["focus"]!,
                (List<string>)parameters["taskIds"]!,
                (DateTimeOffset)parameters["occurredAt"]),
            "resolve" => await Resolve(
                (string)parameters["taskId"]!,
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"],
                (string?)parameters["reason"]),
            "move" => await Move(
                (string)parameters["taskId"]!,
                (string)parameters["fromDay"]!,
                (string)parameters["toDay"]!,
                (string)parameters["reason"]!,
                (string?)parameters["reasonNote"],
                (DateTimeOffset)parameters["occurredAt"]),
            "seal" => await Seal(
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"],
                (string?)parameters["reason"]),
            "reopen" => await Reopen(
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"],
                (string?)parameters["reason"]),
            "declare" => await Declare(
                (string)parameters["day"]!,
                (string)parameters["label"]!,
                (DateTimeOffset)parameters["occurredAt"]),
            "setStatus" => await SetStatus(
                (string)parameters["entityId"]!,
                (string)parameters["status"]!,
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"]),
            "editEntry" => await EditEntry(
                (string)parameters["entryId"]!,
                (string?)parameters["newDescription"],
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"]),
            "standup" => await Standup(
                (string)parameters["day"]!,
                (DateTimeOffset)parameters["occurredAt"]),
            _ => throw new CadenceError("denied", $"Unknown action: {action}"),
        };
    }
}
