using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Event = Cadence.Core.Store.Event;

namespace Cadence.Core.Proof;

/// <summary>
/// Proof export: hash-chained, agent-readable proof file with source links and self-reported labels.
/// Matches macOS Cadence PROOF-FORMAT.md.
/// </summary>
public sealed class ProofExport
{
    public sealed class ProofEntry
    {
        public string Day { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty; // observed, collected, agent, self
        public string Kind { get; set; } = string.Empty;
        public string Prev { get; set; } = string.Empty; // previous event hash (chain linkage)
        public string Hash { get; set; } = string.Empty; // this event's hash
        public string? Ticket { get; set; }
        public string? Time { get; set; }
        public string? Duration { get; set; }
        public string? Link { get; set; } // source link for collected entries
        public string Payload { get; set; } = string.Empty;
    }

    public sealed class ProofFile
    {
        public string Format { get; set; } = "cadence.proof/1";
        public string? RangeFrom { get; set; }
        public string? RangeTo { get; set; }
        public string GenesisHash { get; set; } = string.Empty;
        public string ChainHash { get; set; } = string.Empty;
        public int EntryCount { get; set; }
        public List<ProofEntry> Entries { get; set; } = new();
        public string GeneratedAt { get; set; } = DateTimeOffset.UtcNow.ToString("o");
    }

    public string Export(List<Event> events, string from, string to)
    {
        var proof = new ProofFile
        {
            RangeFrom = from,
            RangeTo = to,
            GenesisHash = events.Count > 0
                ? events[0].Prev
                : "0000000000000000",
        };

        string runningHash = events.Count > 0 ? events[0].Prev : "0000000000000000";
        foreach (var evt in events)
        {
            var payload = CanonicalJson.Deserialize<JsonElement>(evt.PayloadJson);
            proof.Entries.Add(new ProofEntry
            {
                Day = evt.Day,
                Origin = evt.Origin.ToString().ToLowerInvariant(),
                Kind = evt.Kind.ToString().ToLowerInvariant(),
                Prev = evt.Prev,
                Hash = evt.Hash,
                Payload = payload.GetRawText(),
            });

            runningHash = evt.Hash;
        }

        proof.ChainHash = runningHash;
        proof.EntryCount = proof.Entries.Count;

        var json = JsonSerializer.Serialize(proof, new JsonSerializerOptions { WriteIndented = true });
        return json;
    }

    public bool Verify(string proofJson)
    {
        try
        {
            var proof = JsonSerializer.Deserialize<ProofFile>(proofJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (proof == null)
                return false;

            // Entry count must match the number of entries
            if (proof.EntryCount != proof.Entries.Count)
                return false;

            // Empty proof is valid (proof of nothing)
            if (proof.Entries.Count == 0)
                return true;

            // Genesis hash must match first entry's prev hash
            if (proof.GenesisHash != proof.Entries[0].Prev)
                return false;

            // Chain hash must match last entry's hash
            if (proof.ChainHash != proof.Entries[^1].Hash)
                return false;

            // Each entry's prev must link to previous entry's hash
            for (int i = 1; i < proof.Entries.Count; i++)
            {
                if (proof.Entries[i].Prev != proof.Entries[i - 1].Hash)
                    return false;
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Full verification with detailed reasons, used by ProofVerifier.
    /// Returns a list of failure reasons, or empty if valid.
    /// </summary>
    public List<string> VerifyDetailed(string proofJson)
    {
        var reasons = new List<string>();

        try
        {
            var proof = JsonSerializer.Deserialize<ProofFile>(proofJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (proof == null)
            {
                reasons.Add("unreadable file");
                return reasons;
            }

            // Format check
            if (proof.Format != "cadence.proof/1")
                reasons.Add($"unknown format: {proof.Format ?? "missing"}");

            // Entry count check
            if (proof.EntryCount != proof.Entries.Count)
                reasons.Add($"entry count mismatch: header says {proof.EntryCount}, body has {proof.Entries.Count}");

            // Empty proof is valid
            if (proof.Entries.Count == 0)
                return reasons;

            // Genesis hash check
            if (proof.GenesisHash != proof.Entries[0].Prev)
                reasons.Add("genesis hash does not match first event's prev hash");

            // Chain hash check
            if (proof.ChainHash != proof.Entries[^1].Hash)
                reasons.Add("chain hash does not match last event's hash");

            // Linkage check
            for (int i = 1; i < proof.Entries.Count; i++)
            {
                if (proof.Entries[i].Prev != proof.Entries[i - 1].Hash)
                    reasons.Add($"link broken at entry {i}: prev_hash does not match previous event hash");
            }
        }
        catch (Exception ex)
        {
            reasons.Add($"cannot be read: {ex.Message}");
        }

        return reasons;
    }
}
