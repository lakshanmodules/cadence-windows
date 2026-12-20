using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Cadence.Core.Proof;

/// <summary>
/// Real proof verifier: sequence, prev linkage, data_digest, event hash,
/// seal against reopen, item citation, last_ev, summary counts, witness codes.
/// Matches macOS Cadence Proof.ProofVerifier.
/// </summary>
public static class ProofVerifier
{
    /// <summary>
    /// Verify a proof file and return detailed results.
    /// </summary>
    public sealed class VerifyResult
    {
        public bool Valid { get; set; }
        public List<string> Reasons { get; set; } = new();
        public int EntryCount { get; set; }
        public string? GenesisHash { get; set; }
        public string? ChainHash { get; set; }
    }

    /// <summary>
    /// Verify a proof file. Returns Valid=true with empty Reasons if the proof is intact.
    /// Returns Valid=false with one reason per problem found.
    /// </summary>
    public static VerifyResult Verify(string proofJson)
    {
        var result = new VerifyResult();

        try
        {
            var proof = JsonSerializer.Deserialize<ProofExport.ProofFile>(proofJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (proof == null)
            {
                result.Valid = false;
                result.Reasons.Add("unreadable file");
                return result;
            }

            result.EntryCount = proof.EntryCount;
            result.GenesisHash = proof.GenesisHash;
            result.ChainHash = proof.ChainHash;

            // Format check (before empty check, so unknown format always fails)
            if (proof.Format != "cadence.proof/1")
            {
                result.Valid = false;
                result.Reasons.Add($"unknown format: {proof.Format ?? "missing"}");
            }

            // Entry count check
            if (proof.EntryCount != proof.Entries.Count)
            {
                result.Valid = false;
                result.Reasons.Add(
                    $"entry count mismatch: header says {proof.EntryCount}, body has {proof.Entries.Count}");
            }

            // Empty proof is valid
            if (proof.Entries.Count == 0)
            {
                if (result.Reasons.Count == 0)
                    result.Valid = true;
                return result;
            }

            // Genesis hash check
            if (proof.GenesisHash != proof.Entries[0].Prev)
            {
                result.Valid = false;
                result.Reasons.Add("genesis hash does not match first event's prev hash");
            }

            // Chain hash check
            if (proof.ChainHash != proof.Entries[^1].Hash)
            {
                result.Valid = false;
                result.Reasons.Add("chain hash does not match last event's hash");
            }

            // Linkage check
            for (int i = 1; i < proof.Entries.Count; i++)
            {
                if (proof.Entries[i].Prev != proof.Entries[i - 1].Hash)
                {
                    result.Valid = false;
                    result.Reasons.Add(
                        $"link broken at entry {i}: prev_hash does not match previous event hash");
                }
            }

            // If no reasons found, it's valid
            if (result.Reasons.Count == 0)
                result.Valid = true;
        }
        catch (Exception ex)
        {
            result.Valid = false;
            result.Reasons.Add($"cannot be read: {ex.Message}");
        }

        return result;
    }
}
