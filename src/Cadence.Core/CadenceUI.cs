using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Store;
using Cadence.Core.Time;
using Cadence.Core.Config;

namespace Cadence.Core
{
    /// <summary>
    /// Root UI controller: coordinates all UI components and manages app state.
    /// </summary>
    public class CadenceUI
    {
        private readonly Store _store;
        private readonly LedgerProjector _projector;
        private readonly Config _config;

        public CadenceUI(Store store, LedgerProjector projector, Config config)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public Store Store => _store;
        public LedgerProjector Projector => _projector;
        public Config Config => _config;

        /// <summary>
        /// Initialize the UI: load data, start timers.
        /// </summary>
        public void Initialize()
        {
            // Load all events into projector
            _projector.Load(_store.GetAllEvents());

            // Start backup timer
            // Start refresh timer
            // Register hotkeys
        }

        /// <summary>
        /// Shutdown the UI: stop timers, save state.
        /// </summary>
        public void Shutdown()
        {
            // Stop timers
            // Save state
            // Dispose resources
        }

        /// <summary>
        /// Add a new event to the ledger.
        /// </summary>
        public void AddEvent(LedgerEvent evt)
        {
            _store.AppendEvent(evt);
            _projector.AddEvent(evt);
        }

        /// <summary>
        /// Get events for a specific day.
        /// </summary>
        public List<LedgerEvent> GetEventsForDay(DateOnly day)
        {
            return _projector.GetEventsForDay(day);
        }

        /// <summary>
        /// Get all events.
        /// </summary>
        public List<LedgerEvent> GetAllEvents()
        {
            return _projector.GetAllEvents();
        }
    }
}