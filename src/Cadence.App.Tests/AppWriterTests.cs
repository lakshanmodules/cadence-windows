using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cadence.App.State;
using Cadence.Core.Day;
using Cadence.Core.Journal;
using Cadence.Core.Ledger;
using Cadence.Core.Store;
using StoreDb = Cadence.Core.Store.Store;
using Xunit;

namespace Cadence.App.Tests;

/// <summary>
/// Phase 2 App tests: end-to-end through AppWriter (the single write path).
///
/// Covers: log appears in DayContextReader.Found, seal produces witness
/// checkpoint, reopen, declare day off.
/// </summary>
public class AppWriterTests
{
    private static string TempDbPath(string name) =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", $"test_appwriter_{Guid.NewGuid():N}_{name}.db");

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

    // ── End-to-end log through AppWriter ───────────────────────────────

    [Fact]
    public void AppWriterLogAppearsInDayReader()
    {
        var dbPath = TempDbPath("writeread");
        try
        {
            using var store = new StoreDb(dbPath);
            var writer = new AppWriter(store, "app");
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

            // Log through the writer
            var result = writer.Apply("log", new Dictionary<string, object?>
            {
                ["text"] = "Review PR",
                ["day"] = today,
                ["occurredAt"] = occurredAt,
            }).GetAwaiter().GetResult();

            Assert.Equal(WriteResult.Entry, result);

            // Read back through the day reader
            var context = DayContextReader.Read(store, today, occurredAt);

            // The logged entry should appear in the day's entries
            Assert.Contains(context.View.Entries, e => e.Description.Contains("Review PR"));

            // And in Found (accepted entries)
            Assert.Contains(context.Found, e => e.Description.Contains("Review PR"));

            // And in the raw ledger
            var events = store.ReadLedger(today);
            Assert.Contains(events, e => e.Type == EventPayload.EntryCreated);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    // ── Seal produces witness checkpoint ───────────────────────────────

    [Fact]
    public void SealProducesWitnessCheckpoint()
    {
        var dbPath = TempDbPath("witness");
        try
        {
            using var store = new StoreDb(dbPath);
            var writer = new AppWriter(store, "app");
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 18, 0, 0, TimeSpan.Zero);

            // First log something so the day isn't empty
            writer.Apply("log", new Dictionary<string, object?>
            {
                ["text"] = "Morning standup",
                ["day"] = today,
                ["occurredAt"] = occurredAt.AddHours(-8),
            }).GetAwaiter().GetResult();

            // Seal the day
            var result = writer.Apply("seal", new Dictionary<string, object?>
            {
                ["day"] = today,
                ["occurredAt"] = occurredAt,
                ["reason"] = "wrap-up",
            }).GetAwaiter().GetResult();

            Assert.Equal(WriteResult.Sealed, result);

            // Read back and find the seal event + witness checkpoint
            var events = store.ReadLedger(today);
            var sealEvent = events.FirstOrDefault(e => e.Type == EventPayload.DaySeal);
            var checkpoint = events.FirstOrDefault(e => e.Type == EventPayload.WitnessCheckpoint);

            Assert.NotNull(sealEvent);
            Assert.NotNull(checkpoint);

            // Witness code derived from seal event's hash (not the checkpoint's own hash)
            var expectedCode = Cadence.Core.Witness.Witness.Generate(sealEvent.Hash);
            var payload = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(checkpoint.PayloadJson);
            var actualCode = payload.GetProperty("Code").GetString();

            Assert.Equal(expectedCode, actualCode);
            Assert.Equal(16, expectedCode.Length);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    // ── Reopen after seal ──────────────────────────────────────────────

    [Fact]
    public void ReopenAfterSeal()
    {
        var dbPath = TempDbPath("reopen");
        try
        {
            using var store = new StoreDb(dbPath);
            var writer = new AppWriter(store, "app");
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 18, 0, 0, TimeSpan.Zero);

            writer.Apply("seal", new Dictionary<string, object?>
            {
                ["day"] = today,
                ["occurredAt"] = occurredAt,
                ["reason"] = "wrap-up",
            }).GetAwaiter().GetResult();

            // Day should be sealed
            Assert.True(store.IsSealed(today));

            // Reopen
            var result = writer.Apply("reopen", new Dictionary<string, object?>
            {
                ["day"] = today,
                ["occurredAt"] = occurredAt.AddHours(1),
                ["reason"] = "mistake",
            }).GetAwaiter().GetResult();

            Assert.Equal(WriteResult.Reopened, result);

            // Day should no longer be sealed
            Assert.False(store.IsSealed(today));

            // Both seal and reopen events exist
            var events = store.ReadLedger(today);
            Assert.Contains(events, e => e.Type == EventPayload.DaySeal);
            Assert.Contains(events, e => e.Type == EventPayload.DayReopen);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    // ── Declare day off ────────────────────────────────────────────────

    [Fact]
    public void DeclareDayOff()
    {
        var dbPath = TempDbPath("declare");
        try
        {
            using var store = new StoreDb(dbPath);
            var writer = new AppWriter(store, "app");
            var today = "2026-10-02";
            var occurredAt = new DateTimeOffset(2026, 10, 2, 9, 0, 0, TimeSpan.Zero);

            var result = writer.Apply("declare", new Dictionary<string, object?>
            {
                ["day"] = today,
                ["label"] = "sick",
                ["occurredAt"] = occurredAt,
            }).GetAwaiter().GetResult();

            Assert.Equal(WriteResult.Declared, result);

            var events = store.ReadLedger(today);
            Assert.Contains(events, e => e.Type == EventPayload.DayDeclare);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    // ── Edit entry ─────────────────────────────────────────────────────

    [Fact]
    public void EditEntryThroughWriter()
    {
        var dbPath = TempDbPath("edit");
        try
        {
            using var store = new StoreDb(dbPath);
            var writer = new AppWriter(store, "app");
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

            // Log first
            writer.Apply("log", new Dictionary<string, object?>
            {
                ["text"] = "Original text",
                ["day"] = today,
                ["occurredAt"] = occurredAt,
            }).GetAwaiter().GetResult();

            var events = store.ReadLedger(today);
            var entryEvent = events.First(e => e.Type == EventPayload.EntryCreated);

            // Edit it
            var result = writer.Apply("editEntry", new Dictionary<string, object?>
            {
                ["entryId"] = entryEvent.Id,
                ["newDescription"] = "Updated text",
                ["day"] = today,
                ["occurredAt"] = occurredAt.AddHours(1),
            }).GetAwaiter().GetResult();

            Assert.Equal(WriteResult.Entry, result);

            // Read back — should have both original and edit events
            events = store.ReadLedger(today);
            Assert.Contains(events, e => e.Type == EventPayload.EntryEdited);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    // ── Duplicate detection ────────────────────────────────────────────

    [Fact]
    public void JournalDetectsDuplicateTicket()
    {
        var dbPath = TempDbPath("duplicate");
        try
        {
            using var store = new StoreDb(dbPath);
            var journal = new Journal(store);
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

            // First entry with ticket ACME-123456
            store.AppendEvent(today, occurredAt,
                new Actor { Id = "app", Type = "app" },
                EventPayload.EntryCreated,
                "{\"description\":\"first\",\"ticket\":\"ACME-123456\"}",
                kind: Cadence.Core.EntryKind.Activity, origin: Cadence.Core.EntryOrigin.Self);

            // Duplicate ticket, same kind, same day
            Assert.True(journal.HasDuplicate("ACME-123456", Cadence.Core.EntryKind.Activity, today));

            // Different ticket — not a duplicate
            Assert.False(journal.HasDuplicate("ACME-999999", Cadence.Core.EntryKind.Activity, today));

            // Different kind — not a duplicate
            Assert.False(journal.HasDuplicate("ACME-123456", Cadence.Core.EntryKind.PlanTask, today));
        }
        finally
        {
            Cleanup(dbPath);
        }
    }
}
