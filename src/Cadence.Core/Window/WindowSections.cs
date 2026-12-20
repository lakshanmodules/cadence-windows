using System;
using System.Collections.Generic;

using Cadence.Core.Ledger;

using Cadence.Core.Config;

namespace Cadence.Core.Window
{
    /// <summary>
    /// Window sections: coordinates all sections in the main window.
    /// </summary>
    public class WindowSections
    {
        private readonly LedgerProjector _projector;
        private readonly Store _store;
        private readonly Backups _backups;
        private readonly Config _config;

        public WindowSections(LedgerProjector projector, Store store, Backups backups, Config config)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _backups = backups ?? throw new ArgumentNullException(nameof(backups));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public TodaySection Today { get; private set; } = null!;
        public LogSection Log { get; private set; } = null!;
        public InsightsSection Insights { get; private set; } = null!;
        public ProofSection Proof { get; private set; } = null!;
        public RecapSection Recap { get; private set; } = null!;
        public InboxSection Inbox { get; private set; } = null!;
        public SettingsSection Settings { get; private set; } = null!;

        public void Initialize()
        {
            Today = new TodaySection(_projector);
            Log = new LogSection(_projector);
            Insights = new InsightsSection(_projector);
            Proof = new ProofSection(_projector);
            Recap = new RecapSection(_projector);
            Inbox = new InboxSection(_projector);
            Settings = new SettingsSection(_store, _backups, _config);
        }
    }

    public class TodaySection
    {
        private readonly LedgerProjector _projector;

        public TodaySection(LedgerProjector projector)
        {
            _projector = projector;
        }
    }

    public class LogSection
    {
        private readonly LedgerProjector _projector;

        public LogSection(LedgerProjector projector)
        {
            _projector = projector;
        }
    }

    public class InsightsSection
    {
        private readonly LedgerProjector _projector;

        public InsightsSection(LedgerProjector projector)
        {
            _projector = projector;
        }
    }

    public class ProofSection
    {
        private readonly LedgerProjector _projector;

        public ProofSection(LedgerProjector projector)
        {
            _projector = projector;
        }
    }

    public class RecapSection
    {
        private readonly LedgerProjector _projector;

        public RecapSection(LedgerProjector projector)
        {
            _projector = projector;
        }
    }
}