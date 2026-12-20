using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Cadence.Core.Proof;
using Cadence.Core.Time;

namespace Cadence.App.Proof
{
    /// <summary>
    /// Sample proof data for testing and preview.
    /// </summary>
    public static class ProofSpecimens
    {
        /// <summary>
        /// Generate a sample proof file with 10 entries.
        /// </summary>
        public static ProofFile GenerateSampleProof()
        {
            var entries = new List<ProofEntry>();
            var today = DateOnly.FromDateTime(DateTime.Now);

            // Generate 10 sample entries
            for (int i = 0; i < 10; i++)
            {
                var day = today.AddDays(-i);
                var time = new TimeOnly(9 + i, 0);

                entries.Add(new ProofEntry
                {
                    Id = Ulid.NewGuid(),
                    Day = day,
                    PrevHash = i == 0 ? "0" : $"hash-{i - 1}",
                    EventHash = $"hash-{i}",
                    OccurredAt = new DateTimeOffset(day.ToDateTime(time), TimeSpan.Zero),
                    Origin = i % 2 == 0 ? "github" : "self",
                    Kind = "event",
                    Type = i % 3 == 0 ? "merge" : i % 3 == 1 ? "review" : "note",
                    PayloadJson = $"{{\"description\":\"Sample entry {i}\"}}"
                });
            }

            return new ProofFile
            {
                Schema = "cadence.proof/1",
                EntryCount = entries.Count,
                Entries = entries
            };
        }

        /// <summary>
        /// Generate a sample proof file with a broken chain.
        /// </summary>
        public static ProofFile GenerateBrokenProof()
        {
            var proof = GenerateSampleProof();

            // Break the chain at entry 5
            if (proof.Entries.Count > 5)
            {
                proof.Entries[5].PrevHash = "invalid-hash";
            }

            return proof;
        }

        /// <summary>
        /// Generate a sample proof file with invalid genesis.
        /// </summary>
        public static ProofFile GenerateInvalidGenesisProof()
        {
            var proof = GenerateSampleProof();

            // Set genesis hash to something other than "0"
            if (proof.Entries.Count > 0)
            {
                var genesis = proof.Entries.OrderBy(e => e.OccurredAt).First();
                genesis.PrevHash = "invalid-genesis";
            }

            return proof;
        }

        /// <summary>
        /// Generate a minimal proof file with 1 entry.
        /// </summary>
        public static ProofFile GenerateMinimalProof()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return new ProofFile
            {
                Schema = "cadence.proof/1",
                EntryCount = 1,
                Entries = new List<ProofEntry>
                {
                    new ProofEntry
                    {
                        Id = Ulid.NewGuid(),
                        Day = today,
                        PrevHash = "0",
                        EventHash = "hash-0",
                        OccurredAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero),
                        Origin = "self",
                        Kind = "event",
                        Type = "note",
                        PayloadJson = "{\"description\":\"Minimal proof\"}"
                    }
                }
            };
        }

        /// <summary>
        /// Generate an empty proof file.
        /// </summary>
        public static ProofFile GenerateEmptyProof()
        {
            return new ProofFile
            {
                Schema = "cadence.proof/1",
                EntryCount = 0,
                Entries = new List<ProofEntry>()
            };
        }
    }
}