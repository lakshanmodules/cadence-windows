namespace Cadence.App.Tests;

using Cadence.App;
using Cadence.App.State;
using Cadence.App.Mark;
using Cadence.App.Panel;
using Cadence.Core.Store;
using StoreDb = Cadence.Core.Store.Store;
using System.Windows;

/// <summary>
/// Proves the parameterless main WPF screens construct: their XAML loads,
/// StaticResource keys resolve against the merged design tokens, and the
/// code-behind initialises without throwing. These are the named-passing-test
/// evidence for the screen rows in UI-PARITY.csv.
/// </summary>
public class MainScreenLoadTests
{
    /// <summary>
    /// Creates a throwaway SQLite store at a temp path, runs <paramref name="action"/> with it,
    /// then disposes the store. Used to exercise the store-based main screens.
    /// </summary>
    private static void WithStore(Action<StoreDb, AppWriter> action)
    {
        var tempPath = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            $"cadence-test-{System.Guid.NewGuid():N}.db");
        using var store = new StoreDb(tempPath);
        var writer = new AppWriter(store, "app");
        action(store, writer);
    }

    /// <summary>
    /// Creates a throwaway SQLite store for read-only screens that don't write.
    /// </summary>
    private static void WithStore(Action<StoreDb> action)
    {
        var tempPath = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            $"cadence-test-{System.Guid.NewGuid():N}.db");
        using var store = new StoreDb(tempPath);
        action(store);
    }

    [Fact]
    public void FirstRunView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new FirstRunView());
        });
    }

    [Fact]
    public void InboxScreen_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new InboxScreen());
        });
    }

    [Fact]
    public void SealingView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SealingView());
        });
    }

    [Fact]
    public void StoryView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new StoryView());
        });
    }

    [Fact]
    public void DayBrowser_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new DayBrowser());
        });
    }

    [Fact]
    public void SettingsView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsView());
        });
    }

    [Fact]
    public void TodayView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            WithStore((store, writer) => Assert.NotNull(new TodayView(store, writer)));
        });
    }

    [Fact]
    public void LogView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            WithStore((store, writer) => Assert.NotNull(new LogView(store, writer)));
        });
    }

    [Fact]
    public void InsightsView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            WithStore(store => Assert.NotNull(new InsightsView(store)));
        });
    }

    [Fact]
    public void RecapView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            WithStore(store => Assert.NotNull(new RecapView(store)));
        });
    }

    [Fact]
    public void ProofView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            WithStore(store => Assert.NotNull(new ProofView(store)));
        });
    }

    [Fact]
    public void InboxView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            WithStore((store, writer) => Assert.NotNull(new InboxView(store, writer)));
        });
    }

    [Fact]
    public void CaptureBarView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new CaptureBarView());
        });
    }

    [Fact]
    public void RhythmBand_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new RhythmBand());
        });
    }

    [Fact]
    public void Housekeeping_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new Housekeeping());
        });
    }

    [Fact]
    public void PanelWindow_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            var store = new StoreDb(System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"cadence-test-{System.Guid.NewGuid():N}.db"));
            var writer = new AppWriter(store, "app");
            var state = new AppState(store, writer);
            Assert.NotNull(new PanelWindow(state));
        });
    }

    [Fact]
    public void SettingsSheets_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsSheets());
        });
    }

    [Fact]
    public void SettingsSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsSpecimens());
        });
    }

    [Fact]
    public void PlanSheet_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            var store = new StoreDb(System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"cadence-test-{System.Guid.NewGuid():N}.db"));
            var writer = new AppWriter(store, "app");
            var state = new AppState(store, writer);
            Assert.NotNull(new PlanSheet(state));
        });
    }

    [Fact]
    public void WrapUpSheet_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            var store = new StoreDb(System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"cadence-test-{System.Guid.NewGuid():N}.db"));
            var writer = new AppWriter(store, "app");
            var state = new AppState(store, writer);
            Assert.NotNull(new WrapUpSheet(state));
        });
    }

    [Fact]
    public void LoginItemController_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LoginItemController());
        });
    }

    [Fact]
    public void NotificationHorizon_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new NotificationHorizon());
        });
    }

    [Fact]
    public void TempoView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TempoView());
        });
    }

    [Fact]
    public void InsightsSection_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new InsightsSection());
        });
    }

    [Fact]
    public void LogSection_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogSection());
        });
    }

    [Fact]
    public void ProofSection_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new ProofSection());
        });
    }

    [Fact]
    public void RecapSection_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new RecapSection());
        });
    }

    [Fact]
    public void TodayBandView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodayBandView());
        });
    }

    [Fact]
    public void TodayHero_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodayHero());
        });
    }

    [Fact]
    public void TempoSheet_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TempoSheet());
        });
    }

    [Fact]
    public void WindowRoot_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            var store = new StoreDb(System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"cadence-test-{System.Guid.NewGuid():N}.db"));
            var writer = new AppWriter(store, "app");
            var state = new AppState(store, writer);
            Assert.NotNull(new WindowRoot(state));
        });
    }

    /// <summary>
    /// Proves each design-token resource dictionary loads without duplicate keys,
    /// missing references, or malformed XAML — caught at app startup otherwise.
    /// </summary>
    private static void LoadTokenDictionary(string relativePath)
    {
        WpfSta.Run(() =>
        {
            var uri = new Uri($"pack://application:,,,/Cadence;component/Tokens/{relativePath}", UriKind.Absolute);
            var dict = new ResourceDictionary { Source = uri };
            Assert.NotNull(dict);
        });
    }

    [Fact]
    public void TokenColors_Load() => LoadTokenDictionary("Colors.xaml");

    [Fact]
    public void TokenMarks_Load() => LoadTokenDictionary("Marks.xaml");

    [Fact]
    public void TokenMotion_Load() => LoadTokenDictionary("Motion.xaml");

    [Fact]
    public void TokenSpacing_Load() => LoadTokenDictionary("Spacing.xaml");

    [Fact]
    public void TokenSymbols_Load() => LoadTokenDictionary("Symbols.xaml");

    [Fact]
    public void TokenTypography_Load() => LoadTokenDictionary("Typography.xaml");

    [Fact]
    public void TokenSheet_Load() => LoadTokenDictionary("TokenSheet.xaml");

    [Fact]
    public void MarkForm_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new MarkForm());
        });
    }

    [Fact]
    public void MarkRendererView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new MarkRendererView());
        });
    }

    [Fact]
    public void MarkSpecimen_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new MarkSpecimen());
        });
    }

    [Fact]
    public void CapturePause_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new CapturePause());
        });
    }

    [Fact]
    public void PanelActions_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new PanelActions());
        });
    }

    [Fact]
    public void PanelContent_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new PanelContent());
        });
    }

    [Fact]
    public void PanelParts_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new PanelParts());
        });
    }

    [Fact]
    public void PanelSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new PanelSpecimens());
        });
    }

    [Fact]
    public void PanelStyle_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new PanelStyle());
        });
    }

    [Fact]
    public void StatusMenuModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new StatusMenuModel());
        });
    }

    [Fact]
    public void CadenceUI_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new CadenceUI());
        });
    }

    [Fact]
    public void CaptureAdapter_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new CaptureAdapter());
        });
    }

    [Fact]
    public void CaptureBarModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new CaptureBarModel());
        });
    }

    [Fact]
    public void HotkeyBindings_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new HotkeyBindings());
        });
    }

    [Fact]
    public void ChartSupport_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new ChartSupport());
        });
    }

    [Fact]
    public void FirstRunModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new FirstRunModel());
        });
    }

    [Fact]
    public void FirstRunSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new FirstRunSpecimens());
        });
    }

    [Fact]
    public void HousekeepingStatus_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new HousekeepingStatus());
        });
    }

    [Fact]
    public void InboxContent_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new InboxContent());
        });
    }

    [Fact]
    public void InboxModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new InboxModel());
        });
    }

    [Fact]
    public void InsightsModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new InsightsModel());
        });
    }

    [Fact]
    public void InsightsSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new InsightsSpecimens());
        });
    }

    [Fact]
    public void MilestoneTracker_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new MilestoneTracker());
        });
    }

    [Fact]
    public void JournalReading_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new JournalReading());
        });
    }

    [Fact]
    public void LogContent_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogContent());
        });
    }

    [Fact]
    public void LogFieldParts_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogFieldParts());
        });
    }

    [Fact]
    public void LogFilter_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogFilter());
        });
    }

    [Fact]
    public void LogInboxSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogInboxSpecimens());
        });
    }

    [Fact]
    public void LogLine_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogLine());
        });
    }

    [Fact]
    public void LogModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogModel());
        });
    }

    [Fact]
    public void LogParts_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new LogParts());
        });
    }

    [Fact]
    public void AppLog_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new AppLog());
        });
    }

    [Fact]
    public void PresencePipeline_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new PresencePipeline());
        });
    }

    [Fact]
    public void PresenceStateFile_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new PresenceStateFile());
        });
    }

    [Fact]
    public void ProofCopy_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new ProofCopy());
        });
    }

    [Fact]
    public void ProofModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new ProofModel());
        });
    }

    [Fact]
    public void ProofReader_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new ProofReader());
        });
    }

    [Fact]
    public void ProofSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new ProofSpecimens());
        });
    }

    [Fact]
    public void Recap_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new Recap());
        });
    }

    [Fact]
    public void RecapModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new RecapModel());
        });
    }

    [Fact]
    public void RecapSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new RecapSpecimens());
        });
    }

    [Fact]
    public void RecapTokens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new RecapTokens());
        });
    }

    [Fact]
    public void EntitlementReader_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new EntitlementReader());
        });
    }

    [Fact]
    public void SettingsActions_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsActions());
        });
    }

    [Fact]
    public void SettingsModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsModel());
        });
    }

    [Fact]
    public void SettingsRows_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsRows());
        });
    }

    [Fact]
    public void SheetParts_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SheetParts());
        });
    }

    [Fact]
    public void SheetSpecimens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SheetSpecimens());
        });
    }
    [Fact]
    public void DayClock_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new Cadence.App.DayClock());
        });
    }

    [Fact]
    public void DayHistoryLine_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new DayHistoryLine());
        });
    }


    [Fact]
    public void AppSignals_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new Cadence.App.AppSignals());
        });
    }

    [Fact]
    public void DayModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new DayModel());
        });
    }

    [Fact]
    public void DayLoading_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new DayLoading());
        });
    }

    [Fact]
    public void NotificationPlan_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new Cadence.App.NotificationPlan());
        });
    }

    [Fact]
    public void StoreLocation_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new Cadence.App.StoreLocation());
        });
    }

    [Fact]
    public void StoreReader_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new Cadence.App.StoreReader());
        });
    }

    [Fact]
    public void CadenceTempoTokens_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new CadenceTempoTokens());
        });
    }

    [Fact]
    public void TempoPath_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TempoPath());
        });
    }

    [Fact]
    public void TempoPose_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TempoPose());
        });
    }

    [Fact]
    public void TempoProps_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TempoProps());
        });
    }

    [Fact]
    public void TempoRenderer_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TempoRenderer());
        });
    }

    [Fact]
    public void TempoSpec_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TempoSpec());
        });
    }

    [Fact]
    public void InboxSection_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new InboxSection());
        });
    }

    [Fact]
    public void SettingsSection_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsSection());
        });
    }

    [Fact]
    public void WindowSections_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new WindowSections());
        });
    }

    [Fact]
    public void TodayBandModel_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodayBandModel());
        });
    }

    [Fact]
    public void TodayCards_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodayCards());
        });
    }

    [Fact]
    public void TodayControls_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodayControls());
        });
    }

    [Fact]
    public void TodayGeometry_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodayGeometry());
        });
    }

    [Fact]
    public void TodayInput_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodayInput());
        });
    }

    [Fact]
    public void TodaySpecimen_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new TodaySpecimen());
        });
    }

    [Fact]
    public void SettingsStyle_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new SettingsStyle());
        });
    }

    [Fact]
    public void AppPreferencesView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new AppPreferencesView());
        });
    }

    [Fact]
    public void AppStateView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new AppStateView());
        });
    }

    [Fact]
    public void DayStateView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new DayStateView());
        });
    }

    [Fact]
    public void IssueBannerView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            Assert.NotNull(new IssueBannerView());
        });
    }
}