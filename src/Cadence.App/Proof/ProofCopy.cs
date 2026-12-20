using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Proof;
using Cadence.Core.Time;

namespace Cadence.App.Proof
{
    /// <summary>
    /// Creates copies of proof files for sharing or backup.
    /// </summary>
    public class ProofCopy
    {
        private readonly ProofExport _proofExport;
        private readonly ProofReader _proofReader;

        public ProofCopy(ProofExport proofExport, ProofReader proofReader)
        {
            _proofExport = proofExport ?? throw new ArgumentNullException(nameof(proofExport));
            _proofReader = proofReader ?? throw new ArgumentNullException(nameof(proofReader));
        }

        /// <summary>
        /// Create a copy of a proof file.
        /// </summary>
        public ProofFile CopyProof(ProofFile original)
        {
            var copy = new ProofFile
            {
                Schema = original.Schema,
                EntryCount = original.EntryCount,
                Entries = original.Entries.Select(e => new ProofEntry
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
                }).ToList()
            };

            return copy;
        }

        /// <summary>
        /// Create a partial copy containing only entries up to a specific date.
        /// </summary>
        public ProofFile CopyProofUpTo(ProofFile original, DateOnly upToDate)
        {
            var filtered = original.Entries
                .Where(e => e.Day <= upToDate)
                .ToList();

            var copy = new ProofFile
            {
                Schema = original.Schema,
                EntryCount = filtered.Count,
                Entries = filtered.Select(e => new ProofEntry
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
                }).ToList()
            };

            return copy;
        }

        /// <summary>
        /// Create a copy containing only entries from a specific date range.
        /// </summary>
        public ProofFile CopyProofRange(ProofFile original, DateOnly fromDate, DateOnly toDate)
        {
            var filtered = original.Entries
                .Where(e => e.Day >= fromDate && e.Day <= toDate)
                .ToList();

            var copy = new ProofFile
            {
                Schema = original.Schema,
                EntryCount = filtered.Count,
                Entries = filtered.Select(e => new ProofEntry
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
                }).ToList()
            };

            return copy;
        }

        /// <summary>
        /// Validate that a copy matches the original.
        /// </summary>
        public bool ValidateCopy(ProofFile original, ProofFile copy)
        {
            if (original.Schema != copy.Schema)
                return false;

            if (original.EntryCount != copy.EntryCount)
                return false;

            if (original.Entries.Count != copy.Entries.Count)
                return false;

            for (int i = 0; i < original.Entries.Count; i++)
            {
                var orig = original.Entries[i];
                var cp = copy.Entries[i];

                if (orig.Id != cp.Id ||
                    orig.Day != cp.Day ||
                    orig.PrevHash != cp.PrevHash ||
                    orig.EventHash != cp.EventHash ||
                    orig.OccurredAt != cp.OccurredAt ||
                    orig.Origin != cp.Origin ||
                    orig.Kind != cp.Kind ||
                    orig.Type != cp.Type ||
                    orig.PayloadJson != cp.PayloadJson)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Generate a summary of a proof file.
        /// </summary>
        public ProofSummary Summarize(ProofFile proof)
        {
            if (proof.Entries.Count == 0)
            {
                return new ProofSummary
                {
                    EntryCount = 0,
                    DateRange = "No entries",
                    EventTypes = new List<string>()
                };
            }

            var dates = proof.Entries.Select(e => e.Day).OrderBy().ToList();
            var types = proof.Entries.Select(e => e.Type).Distinct().OrderBy().ToList();

            return new ProofSummary
            {
                EntryCount = proof.EntryCount,
                DateRange = $"{dates.First():yyyy-MM-dd} to {dates.Last():yyyy-MM-dd}",
                EventTypes = types
            };
        }
    }

    public class ProofSummary
    {
        public int EntryCount { get; set; }
        public string DateRange { get; set; } = string.Empty;
        public List<string> EventTypes { get; set; } = new();
    }
}