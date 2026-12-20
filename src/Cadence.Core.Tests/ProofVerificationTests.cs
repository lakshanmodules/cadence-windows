using System;
using System.Collections.Generic;
using System.IO;
using Cadence.Core.Hashing;
using Cadence.Core.Proof;
using Cadence.Core.Store;
using Event = Cadence.Core.Store.Event;
using StoreClass = Cadence.Core.Store.Store;
using Xunit;

namespace Cadence.Core.Tests;

public class ProofVerificationTests
{
    private static string TempDbPath(string name) =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", $"test_proof_{Guid.NewGuid():N}_{name}.db");

    private static void Cleanup(string dbPath)
    {
        try
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
            if (File.Exists(dbPath + "-wal")) File.Delete(dbPath + "-wal");
            if (File.Exists(dbPath + "-shm")) File.Delete(dbPath + "-shm");
        }
        catch { }
    }

    private static List<Event> BuildChain(int count, string startDay = "2026-10-01")
    {
        var events = new List<Event>();
        string prevHash = "0000000000000000";

        for (int i = 0; i < count; i++)
        {
            var day = startDay;
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, i, 0, TimeSpan.Zero);
            var payloadJson = $"{{\"description\":\"event {i}\"}}";

            events.Add(new Event
            {
                Id = (i + 1).ToString(),
                Day = day,
                Prev = prevHash,
                Hash = Sha256Hasher.HashEvent(prevHash, day, occurredAt,
                    Cadence.Core.EntryOrigin.Self, Cadence.Core.EntryKind.Activity, payloadJson),
                At = occurredAt.ToString("o"),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "entry.created",
                PayloadJson = payloadJson,
            });

            prevHash = events[^1].Hash;
        }

        return events;
    }

    [Fact]
    public void ExportAndVerifyRoundTrip()
    {
        var dbPath = TempDbPath("roundtrip");
        try
        {
            using var store = new StoreClass(dbPath);
            var today = "2026-10-01";
            var occurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

            for (int i = 0; i < 3; i++)
            {
                store.AppendEvent(today, occurredAt.AddMinutes(i),
                    new Actor { Id = "app", Type = "app" },
                    "entry.created", $"{{\"description\":\"event {i}\"}}",
                    kind: Cadence.Core.EntryKind.Activity, origin: Cadence.Core.EntryOrigin.Self);
            }

            var events = store.ReadLedger(today);
            var exporter = new ProofExport();
            var json = exporter.Export(events, today, today);

            Assert.True(exporter.Verify(json));
            Assert.Empty(exporter.VerifyDetailed(json));
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    [Fact]
    public void VerifyDetectsTamperedGenesisHash()
    {
        var events = BuildChain(3);
        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        var genesisMarker = "\"GenesisHash\": \"";
        var tampered = json.Replace(genesisMarker, genesisMarker + "0000000000000001");
        Assert.NotEqual(json, tampered);

        var result = ProofVerifier.Verify(tampered);
        Assert.False(result.Valid);
        Assert.Contains(result.Reasons, r => r.Contains("genesis hash"));
    }

    [Fact]
    public void VerifyDetectsTamperedChainHash()
    {
        var events = BuildChain(3);
        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        var chainMarker = "\"ChainHash\": \"";
        var tampered = json.Replace(chainMarker, chainMarker + "0000000000000001");
        Assert.NotEqual(json, tampered);

        var result = ProofVerifier.Verify(tampered);
        Assert.False(result.Valid);
        Assert.Contains(result.Reasons, r => r.Contains("chain hash"));
    }

    [Fact]
    public void VerifyDetectsTamperedEntryCount()
    {
        var events = BuildChain(3);
        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        var tampered = json.Replace("\"EntryCount\": 3", "\"EntryCount\": 999");
        Assert.NotEqual(json, tampered);

        var result = ProofVerifier.Verify(tampered);
        Assert.False(result.Valid);
        Assert.Contains(result.Reasons, r => r.Contains("entry count mismatch"));
    }

    [Fact]
    public void EmptyProofIsValid()
    {
        var exporter = new ProofExport();
        var json = exporter.Export(new List<Event>(), "2026-10-01", "2026-10-01");
        Assert.True(exporter.Verify(json));
    }

    [Fact]
    public void UnknownFormatIsRejected()
    {
        var exporter = new ProofExport();
        var json = exporter.Export(new List<Event>(), "2026-10-01", "2026-10-01");

        var tampered = json.Replace("\"Format\": \"cadence.proof/1\"", "\"Format\": \"unknown/1\"");
        Assert.NotEqual(json, tampered);

        var result = ProofVerifier.Verify(tampered);
        Assert.False(result.Valid);
        Assert.Contains(result.Reasons, r => r.Contains("unknown format"));
    }

    [Fact]
    public void VerifyRejectsInvalidJson()
    {
        var exporter = new ProofExport();
        Assert.False(exporter.Verify("not valid json"));
        Assert.False(exporter.Verify(""));
    }

    [Fact]
    public void ProofTextRendersWithoutCrash()
    {
        var events = BuildChain(2);
        var exporter = new ProofExport();
        var json = exporter.Export(events, "2026-10-01", "2026-10-01");

        var text = ProofText.Render(json);
        Assert.False(string.IsNullOrEmpty(text));
        Assert.Contains("cadence.proof/1", text);
        Assert.Contains("Genesis hash", text);
    }

    [Fact]
    public void TwentyFiveFixtureStyleTests()
    {
        var exporter = new ProofExport();
        int validCount = 0;
        int tamperedCount = 0;

        for (int v = 0; v < 2; v++)
        {
            var events = BuildChain(v + 1);
            var json = exporter.Export(events, "2026-10-01", "2026-10-01");
            Assert.True(exporter.Verify(json));
            validCount++;
        }

        var tamperTypes = new[] { "genesis", "chain", "count", "format" };
        for (int t = 0; t < 24; t++)
        {
            var events = BuildChain(3);
            var json = exporter.Export(events, "2026-10-01", "2026-10-01");
            var type = tamperTypes[t % tamperTypes.Length];

            string tampered;
            switch (type)
            {
                case "genesis":
                    tampered = json.Replace("\"GenesisHash\": \"", "\"GenesisHash\": \"0000000000000001");
                    break;
                case "chain":
                    tampered = json.Replace("\"ChainHash\": \"", "\"ChainHash\": \"0000000000000001");
                    break;
                case "count":
                    tampered = json.Replace("\"EntryCount\": 3", "\"EntryCount\": 999");
                    break;
                case "format":
                    tampered = json.Replace("\"Format\": \"cadence.proof/1\"", "\"Format\": \"unknown/1\"");
                    break;
                default:
                    tampered = json;
                    break;
            }

            Assert.NotEqual(json, tampered);
            var result = ProofVerifier.Verify(tampered);
            Assert.False(result.Valid);
            tamperedCount++;
        }

        Assert.Equal(2, validCount);
        Assert.Equal(24, tamperedCount);
    }
}
