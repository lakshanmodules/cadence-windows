using System;
using System.Collections.Generic;
using Cadence.Core.Hashing;
using Cadence.Core.Ledger;
using Cadence.Core.Proof;
using Cadence.Core.Store;
using Event = Cadence.Core.Store.Event;
using Xunit;

namespace Cadence.Core.Tests;

public class ProofVerificationTests
{
    [Fact]
    public void HashChainIsValidForSequentialEvents()
    {
        var events = new List<Event>();
        string prevHash = "0000000000000000";

        for (int i = 0; i < 5; i++)
        {
            var day = $"2026-10-{i + 1:D2}";
            var occurredAt = new DateTimeOffset(2026, 10, i + 1, 9, 0, 0, TimeSpan.Zero);
            var payloadJson = $"{{\"event\":\"{i}\"}}";

            events.Add(new Event
            {
                Id = (i + 1).ToString(),
                Day = day,
                Prev = prevHash,
                Hash = Sha256Hasher.HashEvent(prevHash, day, occurredAt, EntryOrigin.Self, EntryKind.Activity, payloadJson),
                At = occurredAt.ToString("o"),
                Origin = EntryOrigin.Self,
                Kind = EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = payloadJson,
            });

            prevHash = events[^1].Hash;
        }

        // Verify chain: each event's prev_hash equals previous event's event_hash
        for (int i = 1; i < events.Count; i++)
        {
            Assert.Equal(events[i - 1].Hash, events[i].Prev);
        }

        // Genesis event has prev_hash = zeros
        Assert.Equal("0000000000000000", events[0].Prev);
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
            Assert.Equal(events1[i].Hash, events2[i].Hash);
        }

        // Tamper with event 2's payload in chain 2
        var tampered = new List<Event>(events2);
        var event2 = tampered[2];
        tampered[2] = new Event
        {
            Id = event2.Id,
            Day = event2.Day,
            Prev = event2.Prev,
            Hash = event2.Hash, // stale hash — doesn't match new payload
            At = event2.At,
            Origin = event2.Origin,
            Kind = event2.Kind,
            Type = event2.Type,
            PayloadJson = "{\\\"description\\\":\\\"TAMPERED\\\"}",
        };

        // Recompute hash for tampered event
        var tamperedHash = Sha256Hasher.HashEvent(
            tampered[2].Prev, tampered[2].Day,
            DateTimeOffset.Parse(tampered[2].At, null, System.Globalization.DateTimeStyles.RoundtripKind),
            tampered[2].Origin, tampered[2].Kind,
            tampered[2].PayloadJson);

        // The tampered hash should differ from the original
        Assert.NotEqual(event2.Hash, tamperedHash);

        // Chain 3's prev_hash should no longer match tampered event 2's hash
        Assert.NotEqual(tamperedHash, tampered[3].Prev);
    }

    [Fact]
    public void ExportAndVerifyProofRoundTrip()
    {
        var events = new List<Event>
        {
            new Event
            {
                Id = "1",
                Day = "2026-10-01",
                Prev = "0000000000000000",
                Hash = "abcdef0123456789",
                At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
                Origin = EntryOrigin.Self,
                Kind = EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = "{\"description\":\"hello\"}",
            },
            new Event
            {
                Id = "2",
                Day = "2026-10-01",
                Prev = "abcdef0123456789",
                Hash = "1234567890abcdef",
                At = new DateTimeOffset(2026, 10, 1, 10, 0, 0, TimeSpan.Zero).ToString("o"),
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

        // Tampered proof (entry count mismatch) fails verification
        Assert.False(exporter.Verify("{\"EntryCount\":999,\"Entries\":[]}"));
    }

    [Fact]
    public void VerifyRejectsGarbage()
    {
        var exporter = new ProofExport();
        Assert.False(exporter.Verify("not valid json"));
        Assert.False(exporter.Verify(""));
    }

    [Fact]
    public void GenesisHashIsZerosForFirstEvent()
    {
        var events = new List<Event>
        {
            new Event
            {
                Id = "1",
                Day = "2026-10-01",
                Prev = "0000000000000000",
                Hash = "deadbeefcafebabe",
                At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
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
        // First event's prev_hash is zeros, so genesis hash is "0000000000000000"
        Assert.Equal("0000000000000000", genesis);
    }

    [Fact]
    public void EmptyLedgerProducesValidProof()
    {
        var exporter = new ProofExport();
        var json = exporter.Export(new List<Event>(), "2026-10-01", "2026-10-01");

        var doc = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal(0, doc.RootElement.GetProperty("EntryCount").GetInt32());
        Assert.False(string.IsNullOrEmpty(doc.RootElement.GetProperty("GenesisHash").GetString()));
        Assert.False(string.IsNullOrEmpty(doc.RootElement.GetProperty("ChainHash").GetString()));
        Assert.True(exporter.Verify(json));
    }

    private static List<Event> BuildChain(int count)
    {
        var events = new List<Event>();
        string prevHash = "0000000000000000";

        for (int i = 0; i < count; i++)
        {
            var day = $"2026-10-{i + 1:D2}";
            var occurredAt = new DateTimeOffset(2026, 10, i + 1, 9, 0, 0, TimeSpan.Zero);
            var payloadJson = $"{{\\\"description\\\":\\\"event {i}\\\"}}";

            events.Add(new Event
            {
                Id = (i + 1).ToString(),
                Day = day,
                Prev = prevHash,
                Hash = Sha256Hasher.HashEvent(prevHash, day, occurredAt, EntryOrigin.Self, EntryKind.Activity, payloadJson),
                At = occurredAt.ToString("o"),
                Origin = EntryOrigin.Self,
                Kind = EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = payloadJson,
            });

            prevHash = events[^1].Hash;
        }

        return events;
    }
}
