using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Cadence.Core.Day;
using Cadence.Core.Ledger;
using Cadence.Core.Model;
using Cadence.Core.Store;
using Xunit;

namespace Cadence.Core.Tests;

/// <summary>
/// Phase 2 Core tests: one event vocabulary (20 types), hash-chained ledger round trips.
/// AppWriter-level tests live in Cadence.App.Tests.
/// </summary>
public class Phase2Tests
{
    private static string TempDbPath(string name) =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", $"test_phase2_{Guid.NewGuid():N}_{name}.db");

    private static void Cleanup(string dbPath)
    {
        try
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
            if (File.Exists(dbPath + "-wal")) File.Delete(dbPath + "-wal");
            if (File.Exists(dbPath + "-shm")) File.Delete(dbPath + "-shm");
        }
        catch { /* best effort */ }
    }

    // ── 20 event type round trips ──────────────────────────────────────

    [Fact]
    public void AllTwentyEventTypesRoundTrip()
    {
        var dbPath = TempDbPath("roundtrip");
        try
        {
            using var store = new Cadence.Core.Store.Store(dbPath);
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

            // One event of each type, with a minimal payload
            var typesAndPayloads = new[]
            {
                (EventPayload.EntryCreated, "{\"description\":\"hello\"}"),
                (EventPayload.EntryEdited, "{\"entry_id\":\"e1\",\"new_description\":\"hi\"}"),
                (EventPayload.PlanAdd, "{\"task_id\":\"t1\",\"description\":\"task\"}"),
                (EventPayload.PlanCommit, "{\"day\":\"2026-10-01\",\"focus\":\"ship\"}"),
                (EventPayload.TaskResolve, "{\"task_id\":\"t1\"}"),
                (EventPayload.TaskMove, "{\"task_id\":\"t1\",\"to_day\":\"2026-10-02\"}"),
                (EventPayload.TaskSlip, "{\"task_id\":\"t1\",\"reason\":\"blocked\"}"),
                (EventPayload.TaskDrop, "{\"task_id\":\"t1\",\"reason\":\"deprioritized\"}"),
                (EventPayload.DaySeal, "{\"day\":\"2026-10-01\"}"),
                (EventPayload.DayReopen, "{\"day\":\"2026-10-01\"}"),
                (EventPayload.DayDeclare, "{\"day\":\"2026-10-02\",\"label\":\"sick\"}"),
                (EventPayload.StatusSet, "{\"entity_id\":\"t1\",\"status\":\"done\"}"),
                (EventPayload.WitnessCheckpoint, "{\"day\":\"2026-10-01\",\"code\":\"ABCD1234\"}"),
                (EventPayload.GenAISession, "{\"session_id\":\"s1\",\"model\":\"claude\"}"),
                (EventPayload.GenAIUsage, "{\"day\":\"2026-10-01\",\"tool\":\"chat\",\"model\":\"claude\",\"count\":1}"),
                (EventPayload.PresenceSpan, "{\"day\":\"2026-10-01\",\"start_at\":\"09:00\",\"end_at\":\"17:00\"}"),
                (EventPayload.CollectorItem, "{\"collector\":\"github\",\"item_id\":\"pr-123\"}"),
                (EventPayload.HookItem, "{\"hook\":\"pre-commit\",\"item_id\":\"h1\"}"),
                (EventPayload.ImportItem, "{\"importer\":\"mcp\",\"item_id\":\"i1\"}"),
                (EventPayload.Standup, "{\"day\":\"2026-10-01\",\"text\":\"standup text\"}"),
            };

            int i = 0;
            foreach (var (type, payloadJson) in typesAndPayloads)
            {
                i++;
                // Verify type is in AllTypes
                Assert.True(EventPayload.IsKnownType(type), $"Type {type} not in AllTypes");

                var hash = store.AppendEvent(today, occurredAt.AddSeconds(i),
                    new Actor { Id = "app", Type = "app" }, type, payloadJson,
                    kind: Cadence.Core.EntryKind.Activity, origin: Cadence.Core.EntryOrigin.Self);

                // Hash must be non-empty hex
                Assert.False(string.IsNullOrEmpty(hash));
                Assert.True(hash.Length >= 16, $"Hash too short for {type}: {hash}");

                // Read back and assert payload survives
                var events = store.ReadLedger(today);
                var readEvent = events.LastOrDefault(e => e.Type == type);
                Assert.NotNull(readEvent);
                Assert.Equal(payloadJson, readEvent.PayloadJson);
                Assert.Equal(hash, readEvent.Hash);
            }

            // All 20 types should be present in the ledger
            var allTypesInLedger = store.ReadLedger(today).Select(e => e.Type).ToHashSet();
            foreach (var type in EventPayload.AllTypes)
                Assert.Contains(type, allTypesInLedger);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    [Fact]
    public void AllTypesContainsExactlyTwentyTypes()
    {
        Assert.Equal(20, EventPayload.AllTypes.Count);

        // All constants are in the set
        Assert.True(EventPayload.IsKnownType(EventPayload.EntryCreated));
        Assert.True(EventPayload.IsKnownType(EventPayload.EntryEdited));
        Assert.True(EventPayload.IsKnownType(EventPayload.PlanAdd));
        Assert.True(EventPayload.IsKnownType(EventPayload.PlanCommit));
        Assert.True(EventPayload.IsKnownType(EventPayload.TaskResolve));
        Assert.True(EventPayload.IsKnownType(EventPayload.TaskMove));
        Assert.True(EventPayload.IsKnownType(EventPayload.TaskSlip));
        Assert.True(EventPayload.IsKnownType(EventPayload.TaskDrop));
        Assert.True(EventPayload.IsKnownType(EventPayload.DaySeal));
        Assert.True(EventPayload.IsKnownType(EventPayload.DayReopen));
        Assert.True(EventPayload.IsKnownType(EventPayload.DayDeclare));
        Assert.True(EventPayload.IsKnownType(EventPayload.StatusSet));
        Assert.True(EventPayload.IsKnownType(EventPayload.WitnessCheckpoint));
        Assert.True(EventPayload.IsKnownType(EventPayload.GenAISession));
        Assert.True(EventPayload.IsKnownType(EventPayload.GenAIUsage));
        Assert.True(EventPayload.IsKnownType(EventPayload.PresenceSpan));
        Assert.True(EventPayload.IsKnownType(EventPayload.CollectorItem));
        Assert.True(EventPayload.IsKnownType(EventPayload.HookItem));
        Assert.True(EventPayload.IsKnownType(EventPayload.ImportItem));
        Assert.True(EventPayload.IsKnownType(EventPayload.Standup));

        // Unknown type is rejected
        Assert.False(EventPayload.IsKnownType("unknown.type"));
        Assert.False(EventPayload.IsKnownType(""));
        Assert.False(EventPayload.IsKnownType(null!));
    }

    // ── Genesis hash is zeros for first event ──────────────────────────

    [Fact]
    public void FirstEventHasGenesisPrevHash()
    {
        var dbPath = TempDbPath("genesis");
        try
        {
            using var store = new Cadence.Core.Store.Store(dbPath);
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

            store.AppendEvent(today, occurredAt,
                new Actor { Id = "app", Type = "app" },
                EventPayload.EntryCreated, "{\"description\":\"first\"}",
                kind: Cadence.Core.EntryKind.Activity, origin: Cadence.Core.EntryOrigin.Self);

            var events = store.ReadLedger(today);
            Assert.Single(events);
            Assert.Equal("0000000000000000", events[0].Prev);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    // ── Hash chain links events ────────────────────────────────────────

    [Fact]
    public void HashChainLinksConsecutiveEvents()
    {
        var dbPath = TempDbPath("chain");
        try
        {
            using var store = new Cadence.Core.Store.Store(dbPath);
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

            store.AppendEvent(today, occurredAt.AddSeconds(1),
                new Actor { Id = "app", Type = "app" },
                EventPayload.EntryCreated, "{\"description\":\"one\"}",
                kind: Cadence.Core.EntryKind.Activity, origin: Cadence.Core.EntryOrigin.Self);

            store.AppendEvent(today, occurredAt.AddSeconds(2),
                new Actor { Id = "app", Type = "app" },
                EventPayload.EntryCreated, "{\"description\":\"two\"}",
                kind: Cadence.Core.EntryKind.Activity, origin: Cadence.Core.EntryOrigin.Self);

            var events = store.ReadLedger(today).OrderBy(e => e.Seq).ToList();
            Assert.Equal(2, events.Count);
            Assert.Equal(events[0].Hash, events[1].Prev);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }
}
