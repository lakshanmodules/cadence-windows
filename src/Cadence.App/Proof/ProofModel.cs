using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Cadence.Core.Ledger;
using Cadence.Core.Proof;
using Cadence.Core.Time;

namespace Cadence.App.Proof
{
    /// <summary>
    /// Data model for the Proof view. Provides chain verification data.
    /// </summary>
    public class ProofModel : INotifyPropertyChanged
    {
        private readonly LedgerProjector _projector;
        private readonly ProofExport _proofExport;
        private ObservableCollection<ProofChainEntry> _chainEntries = new();
        private ProofStatus _status;

        public ProofModel(LedgerProjector projector, ProofExport proofExport)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _proofExport = proofExport ?? throw new ArgumentNullException(nameof(proofExport));
        }

        public ObservableCollection<ProofChainEntry> ChainEntries
        {
            get => _chainEntries;
            set { _chainEntries = value; OnPropertyChanged(); OnPropertyChanged(nameof(EntryCount)); }
        }

        public ProofStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public int EntryCount => ChainEntries.Count;
        public bool IsValid => Status == ProofStatus.Valid;

        /// <summary>
        /// Refresh the proof chain from the ledger.
        /// </summary>
        public void Refresh()
        {
            var events = _projector.GetAllEvents();
            
            // Build chain entries (most recent first)
            ChainEntries = new ObservableCollection<ProofChainEntry>(
                events
                    .OrderByDescending(e => e.OccurredAt)
                    .Take(10) // Show last 10 entries
                    .Select(e => new ProofChainEntry
                    {
                        Id = e.Id,
                        Day = e.Day,
                        EventHash = e.EventHash,
                        PrevHash = e.PrevHash,
                        Type = e.Type,
                        IsValid = true // Simplified
                    })
                    .ToList()
            );

            // Verify chain
            Status = VerifyChain(events);

            OnPropertyChanged(nameof(EntryCount));
            OnPropertyChanged(nameof(IsValid));
        }

        /// <summary>
        /// Verify the chain integrity.
        /// </summary>
        private ProofStatus VerifyChain(List<LedgerEvent> events)
        {
            if (events.Count == 0)
                return ProofStatus.Empty;

            // Check genesis hash
            var genesis = events.OrderBy(e => e.OccurredAt).First();
            if (genesis.PrevHash != "0")
                return ProofStatus.InvalidGenesis;

            // Check chain continuity
            for (int i = 1; i < events.Count; i++)
            {
                var prev = events[i - 1];
                var current = events[i];

                if (current.PrevHash != prev.EventHash)
                    return ProofStatus.BrokenChain;
            }

            return ProofStatus.Valid;
        }

        /// <summary>
        /// Export proof to JSON.
        /// </summary>
        public string ExportProof()
        {
            var events = _projector.GetAllEvents();
            return _proofExport.Export(events);
        }

        /// <summary>
        /// Get chain hash for the most recent entry.
        /// </summary>
        public string GetChainHash()
        {
            var events = _projector.GetAllEvents();
            if (events.Count == 0) return "empty";

            var latest = events.OrderByDescending(e => e.OccurredAt).First();
            return latest.EventHash;
        }

        /// <summary>
        /// Get genesis hash.
        /// </summary>
        public string GetGenesisHash()
        {
            var events = _projector.GetAllEvents();
            if (events.Count == 0) return "empty";

            var genesis = events.OrderBy(e => e.OccurredAt).First();
            return genesis.EventHash;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public enum ProofStatus
    {
        Empty,
        Valid,
        InvalidGenesis,
        BrokenChain,
    }

    public class ProofChainEntry
    {
        public string Id { get; set; } = string.Empty;
        public DateOnly Day { get; set; }
        public string EventHash { get; set; } = string.Empty;
        public string PrevHash { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsValid { get; set; }
    }
}