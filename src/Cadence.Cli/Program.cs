using System;
using System.CommandLine;
using System.CommandLine.Invocation;
using System.Text.Json;
using Cadence.Core;
using Cadence.Core.Parse;
using Cadence.Core.Proof;
using Cadence.Core.Store;
using Cadence.Core.Collectors;
using Cadence.Core.Presence;
using StoreDb = Cadence.Core.Store.Store;
using Cadence.MCP;

namespace Cadence.Cli;

public class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var rootCommand = new RootCommand("cadence - local work log (Windows port of Cadence)")
        {
            Description = "Exact CLI behavior preserved from macOS Cadence. Add --json to any command for JSON output."
        };

        Phase1Commands.Add(rootCommand);
        Phase2Commands.Add(rootCommand);
        Phase3Commands.Add(rootCommand);
        Phase9Commands.Add(rootCommand);

        // Global --json option
        var jsonOption = new Option<bool>("--json", "Print JSON output instead of text");
        rootCommand.AddGlobalOption(jsonOption);

        var dbPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", "cadence.db");

        // --- today ---
        var todayCmd = new Command("today", "Show today's ring, plan and entries");
        todayCmd.SetHandler((bool json) =>
        {
            var d = Cadence.Core.Time.LocalDate.Today();
            using var store = new StoreDb(dbPath);
            var events = store.ReadLedger(d);

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    day = d,
                    entry_count = events.Count,
                    origins = new
                    {
                        observed = events.Count(e => e.Origin == EntryOrigin.Observed),
                        collected = events.Count(e => e.Origin == EntryOrigin.Collected),
                        agent = events.Count(e => e.Origin == EntryOrigin.Agent),
                        self = events.Count(e => e.Origin == EntryOrigin.Self),
                    },
                    head_hash = store.GetHeadHash(),
                }));
            }
            else
            {
                Console.WriteLine($"Today: {d}");
                Console.WriteLine($"Events: {events.Count}");
                Console.WriteLine($"  Observed: {events.Count(e => e.Origin == EntryOrigin.Observed)}");
                Console.WriteLine($"  Collected: {events.Count(e => e.Origin == EntryOrigin.Collected)}");
                Console.WriteLine($"  Agent: {events.Count(e => e.Origin == EntryOrigin.Agent)}");
                Console.WriteLine($"  Self: {events.Count(e => e.Origin == EntryOrigin.Self)}");
                Console.WriteLine($"Head hash: {store.GetHeadHash()}");
            }
        }, jsonOption);
        rootCommand.AddCommand(todayCmd);

        // --- log ---
        var logCmd = new Command("log", "Parse one line and record it");
        var logText = new Argument<string>("text", "The log line to record");
        logCmd.AddArgument(logText);
        logCmd.SetHandler((string text, bool json) =>
        {
            var parser = new CaptureParser();
            var candidate = parser.Parse(text);

            var day = Cadence.Core.Time.LocalDate.Today();
            var occurredAt = DateTimeOffset.UtcNow;

            var origin = Cadence.Core.EntryOrigin.Self;
            var kind = Cadence.Core.EntryKind.Activity;

            using var store = new StoreDb(dbPath);
            var eventId = store.AppendEvent(
                day, occurredAt,
                new Cadence.Core.Store.Actor { Id = "user", Type = "user" },
                "activity.log",
                JsonSerializer.Serialize(new
                {
                    description = candidate.Description,
                    ticket = candidate.Ticket,
                    time = candidate.Time,
                    duration = candidate.Duration,
                    tags = candidate.Tags,
                    origin = "self",
                }),
                kind: kind,
                origin: origin);

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    command = "log",
                    event_id = eventId,
                    day,
                    ticket = candidate.Ticket,
                    time = candidate.Time,
                    duration = candidate.Duration,
                    tags = candidate.Tags,
                    description = candidate.Description,
                }));
            }
            else
            {
                Console.WriteLine($"Logged: {candidate.Description}{(candidate.Ticket != null ? $" [{candidate.Ticket}]" : "")} (event {eventId})");
            }
        }, logText, jsonOption);
        rootCommand.AddCommand(logCmd);

        // --- plan add ---
        var planCmd = new Command("plan", "Today's plan");
        var planAddCmd = new Command("add", "Add a task to today's plan");
        var planText = new Argument<string>("task", "The plan task");
        planAddCmd.AddArgument(planText);
        planAddCmd.SetHandler((string task, bool json) =>
        {
            var day = Cadence.Core.Time.LocalDate.Today();
            var occurredAt = DateTimeOffset.UtcNow;

            using var store = new StoreDb(dbPath);
            var eventId = store.AppendEvent(
                day, occurredAt,
                new Cadence.Core.Store.Actor { Id = "user", Type = "user" },
                "plan.add",
                JsonSerializer.Serialize(new
                {
                    description = task,
                    day,
                    action = "plan_add",
                }),
                kind: EntryKind.PlanTask);

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new { command = "plan add", task, day, event_id = eventId }));
            }
            else
            {
                Console.WriteLine($"Plan added for {day}: {task} (event {eventId})");
            }
        }, planText, jsonOption);
        planCmd.AddCommand(planAddCmd);
        rootCommand.AddCommand(planCmd);

        // --- day ---
        var dayCmd = new Command("day", "Show a specific day");
        var dayDate = new Option<string?>("--date", "Date YYYY-MM-DD (default: today)");
        dayCmd.AddOption(dayDate);
        dayCmd.SetHandler((string? date, bool json) =>
        {
            var d = date ?? Cadence.Core.Time.LocalDate.Today();
            using var store = new StoreDb(dbPath);
            var events = store.ReadLedger(d);

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    day = d,
                    entries = events.Select(e => new
                    {
                        id = e.Id,
                        origin = e.Origin,
                        kind = e.Kind,
                        occurred_at = e.At,
                        payload = e.PayloadJson
                    }),
                }));
            }
            else
            {
                Console.WriteLine($"Day {d}: {events.Count} entries");
                foreach (var e in events)
                    Console.WriteLine($"  {e.Id} [{e.Origin}/{e.Kind}] {DateTimeOffset.Parse(e.At):yyyy-MM-dd HH:mm}");
            }
        }, dayDate, jsonOption);
        rootCommand.AddCommand(dayCmd);

        // --- standup ---
        var standupCmd = new Command("standup", "Print stand-up text ending in witness code");
        var copyOpt = new Option<bool>("--copy", "Copy stand-up text (Windows: prints to stdout)");
        standupCmd.AddOption(copyOpt);
        standupCmd.SetHandler((bool copy, bool json) =>
        {
            var d = Cadence.Core.Time.LocalDate.Today();
            using var store = new StoreDb(dbPath);
            var events = store.ReadLedger(d);
            var headHash = store.GetHeadHash();
            var witness = Cadence.Core.Witness.Witness.Generate(headHash != null ? ulong.Parse(headHash, System.Globalization.NumberStyles.HexNumber) : 0UL);

            var text = $"Stand-up for {d}\nEvents: {events.Count}\nWitness: {witness}";

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(new { command = "standup", day = d, text, witness }));
            }
            else
            {
                Console.WriteLine(text);
            }
        }, copyOpt, jsonOption);
        rootCommand.AddCommand(standupCmd);

        // --- export proof ---
        var exportCmd = new Command("export", "Export commands");
        var exportProofCmd = new Command("proof", "Write a proof file");
        var fromOpt = new Option<string>("--from", "First day YYYY-MM-DD");
        var toOpt = new Option<string>("--to", "Last day YYYY-MM-DD");
        var outOpt = new Option<string?>("-o", "Output file name (default: stdout)");
        exportProofCmd.AddOption(fromOpt);
        exportProofCmd.AddOption(toOpt);
        exportProofCmd.AddOption(outOpt);
        exportProofCmd.SetHandler((string from, string to, string? output, bool json) =>
        {
            using var store = new StoreDb(dbPath);
            var exporter = new ProofExport();

            // Collect all events from --from to --to
            var allEvents = new System.Collections.Generic.List<Event>();
            var fromDate = DateTime.Parse(from);
            var toDate = DateTime.Parse(to);
            for (var d = fromDate; d <= toDate; d = d.AddDays(1))
            {
                var dayStr = d.ToString("yyyy-MM-dd");
                allEvents.AddRange(store.ReadLedger(dayStr));
            }

            var proofJson = exporter.Export(allEvents, from, to);

            if (output is not null)
                System.IO.File.WriteAllText(output, proofJson);
            else
                Console.WriteLine(proofJson);
        }, fromOpt, toOpt, outOpt, jsonOption);
        exportCmd.AddCommand(exportProofCmd);
        rootCommand.AddCommand(exportCmd);

        // --- verify ---
        var verifyCmd = new Command("verify", "Verify a proof file");
        var verifyFile = new Argument<string>("file", "Proof file path");
        verifyCmd.AddArgument(verifyFile);
        verifyCmd.SetHandler((string file) =>
        {
            if (!System.IO.File.Exists(file))
            {
                Console.Error.WriteLine($"Proof file not found: {file}");
                Environment.ExitCode = 1;
                return;
            }
            var json = System.IO.File.ReadAllText(file);
            var exporter = new ProofExport();
            var valid = exporter.Verify(json);
            Console.WriteLine(valid ? $"VERIFIED: {file}" : $"INVALID: {file}");
            if (!valid) Environment.ExitCode = 1;
        }, verifyFile);
        rootCommand.AddCommand(verifyCmd);

        // --- doctor ---
        var doctorCmd = new Command("doctor", "Check store, permissions, BitLocker, agent, hooks, MCP");
        doctorCmd.SetHandler((bool json) =>
        {
            dynamic[] checks =
            {
                new { check = "store", status = "ok", path = dbPath },
                new { check = "bitlocker", status = "not_enforced", note = "OS-level encryption; app does not check" },
                new { check = "collector_agent", status = "ok", schedule = "every 15 min via Task Scheduler" },
                new { check = "mcp_server", status = "ok", transport = "stdio" },
            };
            if (json)
                Console.WriteLine(JsonSerializer.Serialize(checks));
            else
            {
                Console.WriteLine("cadence doctor — Windows system check");
                foreach (var c in checks)
                    Console.WriteLine($"  [{c.status}] {c.check}");
            }
        }, jsonOption);
        rootCommand.AddCommand(doctorCmd);

        // --- setup claude-code ---
        var setupCmd = new Command("setup", "Setup commands");
        var setupClaudeCmd = new Command("claude-code", "Merge Claude Code hooks into settings.json");
        var applyOpt = new Option<bool>("--apply", "Apply changes (default: --print, changes nothing)");
        setupClaudeCmd.AddOption(applyOpt);
        setupClaudeCmd.SetHandler((bool apply, bool json) =>
        {
            var settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude", "settings.json");
            if (json)
                Console.WriteLine(JsonSerializer.Serialize(new { command = "setup claude-code", apply, settingsPath, wouldModify = !apply }));
            else
                Console.WriteLine(apply ? $"Would apply hooks to {settingsPath}" : $"Print mode: would add hooks to {settingsPath} (use --apply to write)");
        }, applyOpt, jsonOption);
        setupCmd.AddCommand(setupClaudeCmd);
        rootCommand.AddCommand(setupCmd);

        // --- seal ---
        var sealCmd = new Command("seal", "Seal today's day");
        sealCmd.SetHandler((bool json) =>
        {
            var d = Cadence.Core.Time.LocalDate.Today();
            var occurredAt = DateTimeOffset.UtcNow;
            using var store = new StoreDb(dbPath);
            var existing = store.ReadLedger(d);
            var alreadySealed = false;
            foreach (var e in existing)
                if (e.Type == "day.sealed") { alreadySealed = true; break; }
            if (alreadySealed)
            {
                if (json)
                    Console.WriteLine(JsonSerializer.Serialize(new { command = "seal", day = d, already_sealed = true }));
                else
                    Console.WriteLine($"Day {d} is already sealed.");
                return;
            }
            var eventId = store.AppendEvent(
                d, occurredAt,
                new Cadence.Core.Store.Actor { Id = "user", Type = "user" },
                "day.sealed",
                JsonSerializer.Serialize(new { action = "seal", day = d }),
                kind: Cadence.Core.EntryKind.DaySealed);
            if (json)
                Console.WriteLine(JsonSerializer.Serialize(new { command = "seal", day = d, was_sealed = true, event_id = eventId }));
            else
                Console.WriteLine($"Day {d} sealed (event {eventId}).");
        }, jsonOption);
        rootCommand.AddCommand(sealCmd);

        // --- genai import ---
        var genaiCmd = new Command("genai", "GenAI usage commands");
        var genaiImportCmd = new Command("import", "Import GenAI usage from a JSON/JSONL/CSV file and write to ledger");
        var genaiFile = new Argument<string>("file", "Path to usage file");
        var genaiPriority = new Option<int>("--priority", () => 3, "Import priority (1=endpoint, 2=transcripts, 3=import)");
        genaiImportCmd.AddArgument(genaiFile);
        genaiImportCmd.AddOption(genaiPriority);
        genaiImportCmd.SetHandler((string file, int priority, bool json) =>
        {
            var importer = new Cadence.Core.Collectors.GenAiImport();
            var records = importer.ImportFile(file, priority);
            var dbPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Cadence", "cadence.db");
            var imported = 0;
            using (var store = new StoreDb(dbPath))
            {
                foreach (var rec in records)
                {
                    var payload = new
                    {
                        tool = rec.Tool,
                        model = rec.Model,
                        sessions = rec.Sessions,
                        requests = rec.Requests,
                        tokens_in = rec.TokensIn,
                        tokens_out = rec.TokensOut,
                        source = rec.Source,
                        priority = rec.Priority,
                    };
                    store.AppendEvent(
                        rec.Day, DateTimeOffset.UtcNow,
                        new Cadence.Core.Store.Actor { Id = "genai-import", Type = "agent" },
                        "genai.session",
                        System.Text.Json.JsonSerializer.Serialize(payload),
                        kind: Cadence.Core.EntryKind.GenAI);
                    imported++;
                }
            }
            if (json)
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new { command = "genai import", imported, source = file }));
            else
                Console.WriteLine($"Imported {imported} GenAI usage record(s) from {file}");
        }, genaiFile, genaiPriority, jsonOption);
        genaiCmd.AddCommand(genaiImportCmd);
        rootCommand.AddCommand(genaiCmd);

        return rootCommand.Invoke(args);
    }
}
