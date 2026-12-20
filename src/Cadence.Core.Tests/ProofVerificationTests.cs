using System;
using System.Collections.Generic;
using Cadence.Core.Hashing;
using Cadence.Core.Ledger;
using Cadence.Core.Proof;
using Cadence.Core.Store;
using Xunit;

namespace Cadence.Core.Tests;

public class ProofVerificationTests
{
    [Fact]
    public void HashChainIsValidForSequentialEvents()
    {
        var events = new List<LedgerEvent>();
        ulong prevHash = 0;

        for (int i = 0; i < 5; i++)
        {
            var day = $"2026-10-{i + 1:D2}";
            var occurredAt = new DateTimeOffset(2026, 10, i + 1, 9, 0, 0, TimeSpan.Zero);
            var eventHash = Sha256Hasher.HashEvent(
                prevHash, day, occurredAt,
                EntryOrigin.Self, EntryKind.Activity,
                $"{{\"description\":\"event {i}\"}}");

            events.Add(new LedgerEvent
            {
                Id = (ulong)(i + 1),
                Day = day,
                PrevHash = prevHash,
                EventHash = eventHash,
                OccurredAt = occurredAt,
                Origin = EntryOrigin.Self,
                Kind = EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = $"{{\"description\":\"event {i}\"}}",
            });

            prevHash = eventHash;
        }

        // Verify chain: each event's prev_hash equals previous event's event_hash
        for (int i = 1; i < events.Count; i++)
        {
            Assert.Equal(events[i - 1].EventHash, events[i].PrevHash);
        }

        // Genesis event has prev_hash = 0
        Assert.Equal(0UL, events[0].PrevHash);
    }

    [Fact]
    public void TamperingWithPayloadBreaksHashChain()
    {
        // Build two identical chains, then modify one payload
        var events1 = BuildChain(4);
        var events2 = BuildChain(4);

        // Verify they match initially
        for (int i = 0; i < events1.Count; i++)
        {
            Assert.Equal(events1[i].EventHash, events2[i].EventHash);
        }

        // Tamper with event 2's payload in chain 2
        var tampered = new List<LedgerEvent>(events2);
        var event2 = tampered[2];
        tampered[2] = new LedgerEvent
        {
            Id = event2.Id,
            Day = event2.Day,
            PrevHash = event2.PrevHash,
            EventHash = event2.EventHash, // stale hash — doesn't match new payload
            OccurredAt = event2.OccurredAt,
            Origin = event2.Origin,
            Kind = event2.Kind,
            Type = event2.Type,
            PayloadJson = "{\"description\":\"TAMPERED\"}",
        };

        // Recompute hash for tampered event
        var tamperedHash = Sha256Hasher.HashEvent(
            tampered[2].PrevHash, tampered[2].Day, tampered[2].OccurredAt,
            tampered[2].Origin, tampered[2].Kind,
            tampered[2].PayloadJson);

        // The tampered hash should differ from the original
        Assert.NotEqual(event2.EventHash, tamperedHash);

        // Chain 3's prev_hash should no longer match tampered event 2's hash
        Assert.NotEqual(tamperedHash, tampered[3].PrevHash);
    }

    [Fact]
    public void ExportAndVerifyProofRoundTrip()
    {
        var events = new List<LedgerEvent>
        {
            new LedgerEvent
            {
                Id = 1,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 0xABCDEF0123456789,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                Origin = EntryOrigin.Self,
                Kind = EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = "{\"description\":\"hello\"}",
            },
            new LedgerEvent
            {
                Id = 2,
                Day = "2026-10-01",
                PrevHash = 0xABCDEF0123456789,
                EventHash = 0x1234567890ABCDEF,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 10, 0, 0, TimeSpan.Zero),
                Origin = EntryOrigin.Self,
                Kind = EntryKind.PlanTask,
                Type = "plan.add",
                PayloadJson = "{\"description\":\"task\"}",
            },
        };

        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        // Should verify as valid
        Assert.True(exporter.Verify(json));

        // Tamper with entry count — should fail verification
        var tampered = json.Replace("\"EntryCount\": 2", "\"EntryCount\": 999");
        Assert.NotEqual(json, tampered); // confirm replacement happened
        Assert.False(exporter.Verify(tampered));
    }

    [Fact]
    public void GenesisHashIsZerosForFirstEvent()
    {
        var events = new List<LedgerEvent>
        {
            new LedgerEvent
            {
                Id = 1,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 0xDEADBEEFCAFEBABE,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                Origin = EntryOrigin.Self,
                Kind = EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = "{}",
            },
        };

        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        var doc = System.Text.Json.JsonDocument.Parse(json);
        var genesis = doc.RootElement.GetProperty("GenesisHash").GetString();
        // First event's prev_hash is 0, so genesis hash is "0000000000000000"
        Assert.Equal("0000000000000000", genesis);
    }

    [Fact]
    public void EmptyLedgerProducesValidProof()
    {
        var exporter = new ProofExport();
        var json = exporter.Export(new List<LedgerEvent>(), "2026-10-01", "2026-10-01");

        var doc = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal(0, doc.RootElement.GetProperty("EntryCount").GetInt32());
        Assert.False(string.IsNullOrEmpty(doc.RootElement.GetProperty("GenesisHash").GetString()));
        Assert.False(string.IsNullOrEmpty(doc.RootElement.GetProperty("ChainHash").GetString()));
        Assert.True(exporter.Verify(json));
    }

    private static List<LedgerEvent> BuildChain(int count)
    {
        var events = new List<LedgerEvent>();
        ulong prevHash = 0;

        for (int i = 0; i < count; i++)
        {
            var day = $"2026-10-{i + 1:D2}";
            var occurredAt = new DateTimeOffset(2026, 10, i + 1, 9, 0, 0, TimeSpan.Zero);
            var eventHash = Sha256Hasher.HashEvent(
                prevHash, day, occurredAt,
                EntryOrigin.Self, EntryKind.Activity,
                $"{{\"description\":\"event {i}\"}}");

            events.Add(new LedgerEvent
            {
                Id = (ulong)(i + 1),
                Day = day,
                PrevHash = prevHash,
                EventHash = eventHash,
                OccurredAt = occurredAt,
                Origin = EntryOrigin.Self,
                Kind = EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = $"{{\"description\":\"event {i}\"}}",
            });

            prevHash = eventHash;
        }

        return events;
    }
}
