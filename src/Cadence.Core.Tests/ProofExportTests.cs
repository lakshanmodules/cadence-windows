using System;
using System.Collections.Generic;
using Cadence.Core.Proof;
using Xunit;

namespace Cadence.Core.Tests;

public class ProofExportTests
{
    [Fact]
    public void ExportProducesValidProofStructure()
    {
        var events = new List<Cadence.Core.LedgerEvent>
        {
            new Cadence.Core.LedgerEvent
            {
                Id = 1,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 0xABCDEF0123456789,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = "{\"description\":\"hello\"}",
            },
            new Cadence.Core.LedgerEvent
            {
                Id = 2,
                Day = "2026-10-01",
                PrevHash = 0xABCDEF0123456789,
                EventHash = 0x1234567890ABCDEF,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 10, 0, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.PlanTask,
                Type = "plan.add",
                PayloadJson = "{\"description\":\"task\"}",
            },
        };

        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        // Should be valid JSON
        var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.True(root.TryGetProperty("GenesisHash", out _));
        Assert.True(root.TryGetProperty("ChainHash", out _));
        Assert.True(root.TryGetProperty("EntryCount", out _));
        Assert.True(root.TryGetProperty("Entries", out _));
        Assert.Equal(2, root.GetProperty("EntryCount").GetInt32());
        Assert.Equal(2, root.GetProperty("Entries").GetArrayLength());
    }

    [Fact]
    public void ExportHasGenesisAndChainHash()
    {
        var events = new List<Cadence.Core.LedgerEvent>
        {
            new Cadence.Core.LedgerEvent
            {
                Id = 1,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 0xABCDEF0123456789,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = "{}",
            },
        };

        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        var doc = System.Text.Json.JsonDocument.Parse(json);
        var genesis = doc.RootElement.GetProperty("GenesisHash").GetString();
        var chain = doc.RootElement.GetProperty("ChainHash").GetString();

        Assert.False(string.IsNullOrEmpty(genesis));
        Assert.False(string.IsNullOrEmpty(chain));
        // Genesis hash for first event with prevHash=0 is "0000000000000000" (16 hex zeros)
        Assert.Equal("0000000000000000", genesis);
    }

    [Fact]
    public void VerifyAcceptsExportedProof()
    {
        var events = new List<Cadence.Core.LedgerEvent>
        {
            new Cadence.Core.LedgerEvent
            {
                Id = 1,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 0xABCDEF0123456789,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = "{}",
            },
        };

        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        // The C# Verify method checks EntryCount matches Entries.Count
        Assert.True(exporter.Verify(json));
    }

    [Fact]
    public void EmptyEventsProducesValidProof()
    {
        var exporter = new ProofExport();
        var json = exporter.Export(new List<Cadence.Core.LedgerEvent>(), "2026-10-01", "2026-10-01");

        var doc = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal(0, doc.RootElement.GetProperty("EntryCount").GetInt32());
        Assert.False(string.IsNullOrEmpty(doc.RootElement.GetProperty("GenesisHash").GetString()));
        Assert.False(string.IsNullOrEmpty(doc.RootElement.GetProperty("ChainHash").GetString()));
    }

    [Fact]
    public void VerifyRejectsTamperedProof()
    {
        var events = new List<Cadence.Core.LedgerEvent>
        {
            new Cadence.Core.LedgerEvent
            {
                Id = 1,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 0xABCDEF0123456789,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = "{}",
            },
        };

        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        // Tamper with the entry count (JSON uses ": " with space after colon)
        var tampered = json.Replace("\"EntryCount\": 1", "\"EntryCount\": 999");
        Assert.NotEqual(json, tampered); // confirm replacement happened
        Assert.False(exporter.Verify(tampered));
    }
}
