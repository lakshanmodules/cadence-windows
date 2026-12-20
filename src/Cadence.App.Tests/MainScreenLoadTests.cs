namespace Cadence.App.Tests;

using Cadence.Core.Store;
using StoreDb = Cadence.Core.Store.Store;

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
            WithStore(store => Assert.NotNull(new TodayView(store)));
        });
    }

    [Fact]
    public void LogView_Constructs()
    {
        WpfSta.Run(() =>
        {
            WpfSta.EnsureApplication();
            WithStore(store => Assert.NotNull(new LogView(store)));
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
            WithStore(store => Assert.NotNull(new InboxView(store)));
        });
    }
}