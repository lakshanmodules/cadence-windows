namespace Cadence.App.Tests;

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
}