using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Window.Today
{
    /// <summary>
    /// Today geometry: layout calculations for the Today view.
    /// </summary>
    public class TodayGeometry
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;

        public TodayGeometry(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; }
        }

        public int HeroHeight => 120;
        public int CardHeight => 80;
        public int MetricsHeight => 100;
        public int FoundHeight => 60;
        public int LogFieldHeight => 80;
        public int SpacingBetween => 16;

        public int TotalContentHeight => HeroHeight + CardHeight + MetricsHeight + FoundHeight + LogFieldHeight + (SpacingBetween * 4);

        public List<LayoutSection> GetLayoutSections()
        {
            return new List<LayoutSection>
            {
                new LayoutSection { Name = "Hero", Height = HeroHeight },
                new LayoutSection { Name = "Cards", Height = CardHeight },
                new LayoutSection { Name = "Metrics", Height = MetricsHeight },
                new LayoutSection { Name = "Found", Height = FoundHeight },
                new LayoutSection { Name = "LogField", Height = LogFieldHeight },
            };
        }
    }

    public class LayoutSection
    {
        public string Name { get; set; } = string.Empty;
        public int Height { get; set; }
    }
}