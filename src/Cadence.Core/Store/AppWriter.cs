using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Store
{
    /// <summary>
    /// App writer: handles writing events to the store with validation.
    /// </summary>
    public class AppWriter
    {
        private readonly Store _store;
        private readonly LedgerProjector _projector;

        public AppWriter(Store store, LedgerProjector projector)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        public void WriteEvent(LedgerEvent evt)
        {
            if (evt == null)
                throw new ArgumentNullException(nameof(evt));

            // Validate event
            ValidateEvent(evt);

            // Write to store
            _store.AppendEvent(evt);

            // Update projector
            _projector.AddEvent(evt);

            // Emit signal
            AppSignals.Instance.Emit(AppSignals.EventAdded, evt);
        }

        public void WriteEvents(IEnumerable<LedgerEvent> events)
        {
            foreach (var evt in events)
            {
                WriteEvent(evt);
            }
        }

        private void ValidateEvent(LedgerEvent evt)
        {
            if (string.IsNullOrEmpty(evt.Id))
                throw new ArgumentException("Event ID is required");

            if (string.IsNullOrEmpty(evt.Type))
                throw new ArgumentException("Event type is required");

            if (evt.Day == default)
                throw new ArgumentException("Event day is required");

            if (evt.OccurredAt == default)
                throw new ArgumentException("Event occurred_at is required");
        }
    }
}