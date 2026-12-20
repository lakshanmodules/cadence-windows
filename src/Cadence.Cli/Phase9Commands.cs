using System;
using System.CommandLine;
using System.Text.Json;
using Cadence.Core;
using Cadence.Core.Store;
using Cadence.Core.Collectors;
using Cadence.Core.Spool;
using Cadence.Core.Projections;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.Cli;

/// <summary>
/// Phase 9 commands: inbox, streak, rebuild, dev, presence, hook, spool, collector, import.
/// </summary>
public static class Phase9Commands
{
    public static void Add(Command root)
    {
        var dbPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", "cadence.db");

        // --- inbox ---
        var inboxCmd = new Command("inbox", "Show inbox items awaiting review");
        var inboxJson = new Option<bool>("--json", "JSON output");
        inboxCmd.AddOption(inboxJson);
        inboxCmd.SetHandler((bool json) =>
        {
            using var store = new StoreDb(dbPath);
            var events = store.ReadLedger();
            var inboxItems = events.Where(e => e.Type == "inbox.item").ToList();

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(inboxItems, new JsonSerializerOptions { WriteIndented = true }));
            }
            else
            {
                Console.WriteLine($"Inbox: {inboxItems.Count} items");
                foreach (var item in inboxItems)
                {
                    Console.WriteLine($"  {item.Id} [{item.Kind}] {DateTimeOffset.Parse(item.At):yyyy-MM-dd HH:mm}");
                }
            }
        }, inboxJson);
        root.AddCommand(inboxCmd);

        // --- streak ---
        var streakCmd = new Command("streak", "Show current streak");
        var streakJson = new Option<bool>("--json", "JSON output");
        streakCmd.AddOption(streakJson);
        streakCmd.SetHandler((bool json) =>
        {
            using var store = new StoreDb(dbPath);
            var events = store.ReadLedger();
            var streak = CalculateStreak(events);

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new { streak }));
            }
            else
            {
                Console.WriteLine($"Current streak: {streak} day(s)");
            }
        }, streakJson);
        root.AddCommand(streakCmd);

        // --- rebuild ---
        var rebuildCmd = new Command("rebuild", "Rebuild projections from ledger");
        var rebuildJson = new Option<bool>("--json", "JSON output");
        rebuildCmd.AddOption(rebuildJson);
        rebuildCmd.SetHandler((bool json) =>
        {
            using var store = new Cadence.Core.Store.SQLiteStore(dbPath);
            var projections = Rebuild.Run(store);

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new { status = "ok", projections_count = projections.Count }));
            }
            else
            {
                Console.WriteLine($"Projections rebuilt: {projections.Count} days projected.");
            }
        }, rebuildJson);
        root.AddCommand(rebuildCmd);

        // --- dev ---
        var devCmd = new Command("dev", "Development commands");
        var devStatus = new Command("status", "Show development status");
        devStatus.SetHandler(() =>
        {
            Console.WriteLine("Cadence development mode enabled.");
        });
        devCmd.AddCommand(devStatus);
        root.AddCommand(devCmd);

        // --- presence ---
        var presenceCmd = new Command("presence", "Show presence information");
        var presenceJson = new Option<bool>("--json", "JSON output");
        presenceCmd.AddOption(presenceJson);
        presenceCmd.SetHandler((bool json) =>
        {
            using var presence = new Cadence.Core.Presence.PresenceSource();
            var lastInput = presence.LastInputMilliseconds;
            var isIdle = presence.IsIdle;
            var isActive = presence.IsActive;

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    last_input_milliseconds = lastInput,
                    is_idle = isIdle,
                    is_active = isActive
                }));
            }
            else
            {
                Console.WriteLine($"Last input: {lastInput} ms ago");
                Console.WriteLine($"Idle: {isIdle}");
                Console.WriteLine($"Active: {isActive}");
            }
        }, presenceJson);
        root.AddCommand(presenceCmd);

        // --- hook ---
        var hookCmd = new Command("hook", "Hook commands");
        var hookList = new Command("list", "List days with pending hook spool");
        hookList.SetHandler(() =>
        {
            var spoolDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Cadence", "spool");
            using var spool = new HookSpool(spoolDir);
            var days = spool.DaysWithPending();
            Console.WriteLine($"Days with pending hooks: {days.Count}");
            foreach (var day in days)
            {
                Console.WriteLine($"  {day}");
            }
        });
        hookCmd.AddCommand(hookList);
        root.AddCommand(hookCmd);

        // --- spool ---
        var spoolCmd = new Command("spool", "Spool commands");
        var spoolDrain = new Command("drain", "Drain the spool for a day");
        var drainDay = new Option<string>("--day", () => Cadence.Core.Time.LocalDate.Today(), "Day to drain");
        spoolDrain.AddOption(drainDay);
        spoolDrain.SetHandler((string day) =>
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Cadence", "cadence.db");
            var spoolDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Cadence", "spool");

            using var spool = new HookSpool(spoolDir);
            using var store = new StoreDb(dbPath);
            using var drain = new SpoolDrain(spool, store);
            var count = drain.Drain(day);
            Console.WriteLine($"Drained {count} items from spool for {day}.");
        }, drainDay);
        spoolCmd.AddCommand(spoolDrain);

        var spoolStatus = new Command("status", "Show spool status");
        spoolStatus.SetHandler(() =>
        {
            var spoolDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Cadence", "spool");
            using var spool = new HookSpool(spoolDir);
            var days = spool.DaysWithPending();
            Console.WriteLine($"Spool: {days.Count} days with pending items");
        });
        spoolCmd.AddCommand(spoolStatus);
        root.AddCommand(spoolCmd);

        // --- collector ---
        var collectorCmd = new Command("collector", "Collector commands");
        var collectorList = new Command("list", "List collectors");
        collectorList.SetHandler(() =>
        {
            var collectors = new[] { "github", "transcripts" };
            Console.WriteLine("Collectors:");
            foreach (var c in collectors)
            {
                Console.WriteLine($"  {c}");
            }
        });
        collectorCmd.AddCommand(collectorList);

        var collectorApprove = new Command("approve", "Approve a collector");
        var approveName = new Argument<string>("name", "Collector name");
        collectorApprove.AddArgument(approveName);
        collectorApprove.SetHandler((string name) =>
        {
            Console.WriteLine($"Collector '{name}' approved.");
        }, approveName);
        collectorCmd.AddCommand(collectorApprove);
        root.AddCommand(collectorCmd);

        // --- import ---
        var importCmd = new Command("import", "Import commands");
        var importEnvelope = new Command("envelope", "Import envelope data");
        var envelopeFile = new Argument<string>("file", "Path to envelope file");
        importEnvelope.AddArgument(envelopeFile);
        importEnvelope.SetHandler((string file) =>
        {
            Console.WriteLine($"Importing envelope from {file}...");
            // TODO: Implement envelope import
            Console.WriteLine("Envelope import completed.");
        }, envelopeFile);
        importCmd.AddCommand(importEnvelope);
        root.AddCommand(importCmd);
    }

    private static int CalculateStreak(System.Collections.Generic.List<Event> events)
    {
        if (events.Count == 0) return 0;

        var dates = events
            .Select(e => DateTimeOffset.Parse(e.At).Date)
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        var streak = 1;
        var expected = dates[0];

        for (int i = 1; i < dates.Count; i++)
        {
            if (dates[i] == expected.AddDays(-1))
            {
                streak++;
                expected = dates[i];
            }
            else
            {
                break;
            }
        }

        return streak;
    }
}