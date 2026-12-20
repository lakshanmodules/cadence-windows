using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Cadence.Core.Ledger;
using Cadence.Core.Proof;
using Cadence.Core.Time;

namespace Cadence.App.Proof
{
    /// <summary>
    /// Reads and validates proof files.
    /// </summary>
    public class ProofReader
    {
        private readonly ProofExport _proofExport;

        public ProofReader(ProofExport proofExport)
        {
            _proofExport = proofExport ?? throw new ArgumentNullException(nameof(proofExport));
        }

        /// <summary>
        /// Read a proof file from disk.
        /// </summary>
        public ProofFile ReadProofFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Proof file not found: {filePath}");

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<ProofFile>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? throw new InvalidDataException("Invalid proof file");
        }

        /// <summary>
        /// Validate a proof file.
        /// </summary>
        public ProofValidationResult ValidateProof(ProofFile proof)
        {
            var result = new ProofValidationResult();

            // Check schema
            if (proof.Schema != "cadence.proof/1")
            {
                result.Errors.Add($"Invalid schema: {proof.Schema}");
                return result;
            }

            // Check entry count
            if (proof.Entries.Count != proof.EntryCount)
            {
                result.Errors.Add($"Entry count mismatch: {proof.Entries.Count} vs {proof.EntryCount}");
            }

            // Check genesis hash
            if (proof.Entries.Count > 0)
            {
                var genesis = proof.Entries.OrderBy(e => e.OccurredAt).First();
                if (genesis.PrevHash != "0")
                {
                    result.Errors.Add("Genesis hash is not zero");
                }
            }

            // Check chain continuity
            var sorted = proof.Entries.OrderBy(e => e.OccurredAt).ToList();
            for (int i = 1; i < sorted.Count; i++)
            {
                if (sorted[i].PrevHash != sorted[i - 1].EventHash)
                {
                    result.Errors.Add($"Broken chain at entry {i}: expected {sorted[i - 1].EventHash}, got {sorted[i].PrevHash}");
                }
            }

            result.IsValid = result.Errors.Count == 0;
            return result;
        }

        /// <summary>
        /// Compare two proof files.
        /// </summary>
        public ProofComparisonResult CompareProofs(ProofFile proof1, ProofFile proof2)
        {
            var result = new ProofComparisonResult();

            // Check if same schema
            result.SameSchema = proof1.Schema == proof2.Schema;

            // Check entry counts
            result.SameEntryCount = proof1.EntryCount == proof2.EntryCount;

            // Check if identical
            result.IsIdentical = proof1.Entries.Count == proof2.Entries.Count &&
                                 proof1.Entries.Zip(proof2.Entries, (e1, e2) => e1.EventHash == e2.EventHash)
                                             .All(equal => equal);

            return result;
        }

        /// <summary>
        /// Extract events from a proof file.
        /// </summary>
        public List<LedgerEvent> ExtractEvents(ProofFile proof)
        {
            return proof.Entries.Select(e => new LedgerEvent
            {
                Id = e.Id,
                Day = e.Day,
                PrevHash = e.PrevHash,
                EventHash = e.EventHash,
                OccurredAt = e.OccurredAt,
                Origin = e.Origin,
                Kind = e.Kind,
                Type = e.Type,
                PayloadJson = e.PayloadJson
            }).ToList();
        }
    }

    public class ProofValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public class ProofComparisonResult
    {
        public bool SameSchema { get; set; }
        public bool SameEntryCount { get; set; }
        public bool IsIdentical { get; set; }
    }
}