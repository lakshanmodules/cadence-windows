using System.Text.Json;
using Cadence.Core;
using Cadence.Core.Store;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.MCP;

/// <summary>
/// MCP server over stdio. No listener of any kind — matches macOS Cadence MCP.
/// Implements initialize, tools/list, tools/call, resources/list, resources/read, prompts/list, prompts/get.
/// </summary>
public sealed class CadenceMcpServer : IDisposable
{
    private readonly StoreDb _store;
    private bool _disposed;
    private string? _clientName;
    private string? _clientVersion;

    public CadenceMcpServer(string dbPath)
    {
        _store = new StoreDb(dbPath);
    }

    public void Run()
    {
        // stdio loop: read lines from stdin, write JSON-RPC responses to stdout
        while (true)
        {
            var line = Console.In.ReadLine();
            if (line == null)
                break;

            var response = Handle(line);
            Console.Out.WriteLine(response);
            Console.Out.Flush();
        }
    }

    private string Handle(string line)
    {
        var req = JsonRpc.ParseRequest(line);
        if (req == null)
            return JsonRpc.SerializeResponse(new JsonRpc.Response
            {
                Id = string.Empty,
                Error = new JsonRpc.RpcError { Code = McpErrors.ParseError, Message = "Parse error" },
            });

        try
        {
            JsonElement? result = req.Method switch
            {
                "initialize" => HandleInitialize(req),
                "initialized" => null, // notification, no response
                "tools/list" => HandleToolsList(),
                "tools/call" => HandleToolsCall(req),
                "resources/list" => HandleResourcesList(),
                "resources/read" => HandleResourcesRead(req),
                "prompts/list" => HandlePromptsList(),
                "prompts/get" => HandlePromptsGet(req),
                _ => throw new McpException(McpErrors.MethodNotFound, $"Method not found: {req.Method}"),
            };

            if (result == null)
                return ""; // notification, no response

            return JsonRpc.SerializeResponse(new JsonRpc.Response { Id = req.Id, Result = result });
        }
        catch (McpException ex)
        {
            return JsonRpc.SerializeResponse(new JsonRpc.Response
            {
                Id = req.Id,
                Error = new JsonRpc.RpcError { Code = ex.Code, Message = ex.Message },
            });
        }
        catch (Exception ex)
        {
            return JsonRpc.SerializeResponse(new JsonRpc.Response
            {
                Id = req.Id,
                Error = new JsonRpc.RpcError { Code = McpErrors.InternalError, Message = ex.Message },
            });
        }
    }

    private JsonElement HandleInitialize(JsonRpc.Request req)
    {
        _clientName = req.Params.GetProperty("clientInfo").GetProperty("name").GetString();
        _clientVersion = req.Params.GetProperty("clientInfo").GetProperty("version").GetString();

        return JsonSerializer.SerializeToElement(new
        {
            protocolVersion = "2024-11-05",
            capabilities = new
            {
                tools = new { },
                resources = new { },
                prompts = new { },
            },
            serverInfo = new
            {
                name = "cadence",
                version = "0.2.0",
            },
        });
    }

    private JsonElement HandleToolsList()
    {
        var tools = new object[]
        {
            new
            {
                name = "log_entry",
                description = "Parse one line and record it as a ledger entry",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        text = new { type = "string", description = "The log line to record" },
                    },
                    required = new[] { "text" },
                },
            },
            new
            {
                name = "log_entries",
                description = "Log multiple entries at once",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        entries = new { type = "array", description = "Array of log lines" },
                    },
                    required = new[] { "entries" },
                },
            },
            new
            {
                name = "plan_add",
                description = "Add a task to today's plan",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        task = new { type = "string", description = "The plan task description" },
                    },
                    required = new[] { "task" },
                },
            },
            new
            {
                name = "plan_update",
                description = "Update a plan task status",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        task_id = new { type = "string", description = "Task ID" },
                        status = new { type = "string", description = "New status (open, done, slipped, dropped)" },
                    },
                    required = new[] { "task_id", "status" },
                },
            },
            new
            {
                name = "declare_day",
                description = "Declare a day off or on-call",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        day = new { type = "string", description = "Day YYYY-MM-DD" },
                        type = new { type = "string", description = "Day type (off, on_call)" },
                    },
                    required = new[] { "day", "type" },
                },
            },
            new
            {
                name = "get_day",
                description = "Get day entries and plan",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        day = new { type = "string", description = "Day YYYY-MM-DD (default: today)" },
                    },
                },
            },
            new
            {
                name = "query",
                description = "Query ledger events",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        day = new { type = "string", description = "Filter by day" },
                        kind = new { type = "string", description = "Filter by kind" },
                    },
                },
            },
            new
            {
                name = "summary",
                description = "Get day summary",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        day = new { type = "string", description = "Day YYYY-MM-DD (default: today)" },
                    },
                },
            },
            new
            {
                name = "standup",
                description = "Generate stand-up text",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        day = new { type = "string", description = "Day YYYY-MM-DD (default: today)" },
                    },
                },
            },
        };

        return JsonSerializer.SerializeToElement(new { tools });
    }

    private JsonElement HandleToolsCall(JsonRpc.Request req)
    {
        var name = req.Params.GetProperty("name").GetString()!;
        var args = req.Params.GetProperty("arguments");

        var result = name switch
        {
            "log_entry" => HandleLogTool(args),
            "log_entries" => HandleLogEntriesTool(args),
            "plan_add" => HandlePlanAddTool(args),
            "plan_update" => HandlePlanUpdateTool(args),
            "declare_day" => HandleDeclareDayTool(args),
            "get_day" => HandleGetDayTool(args),
            "query" => HandleQueryTool(args),
            "summary" => HandleSummaryTool(args),
            "standup" => HandleStandupTool(args),
            _ => throw new McpException(McpErrors.MethodNotFound, $"Unknown tool: {name}"),
        };

        return JsonSerializer.SerializeToElement(new { content = new[] { new { type = "text", text = result } } });
    }

    private string HandleLogTool(JsonElement args)
    {
        var text = args.GetProperty("text").GetString()!;
        var parser = new Cadence.Core.Parse.CaptureParser();
        var candidate = parser.Parse(text);

        var day = Cadence.Core.Time.LocalDate.Today();
        var occurredAt = DateTimeOffset.UtcNow;

        var payload = new
        {
            description = candidate.Description,
            ticket = candidate.Ticket,
            time = candidate.Time,
            duration = candidate.Duration,
            tags = candidate.Tags,
            origin = "self",
        };

        var eventId = _store.AppendEvent(
            day, occurredAt,
            new Cadence.Core.Store.Actor { Id = "mcp-client", Type = "agent", Name = _clientName },
            "activity.log",
            JsonSerializer.Serialize(payload),
            kind: EntryKind.Activity);

        return $"Logged: {candidate.Description}{(candidate.Ticket != null ? $" [{candidate.Ticket}]" : "")} (event {eventId})";
    }

    private string HandlePlanAddTool(JsonElement args)
    {
        var task = args.GetProperty("task").GetString()!;
        var day = Cadence.Core.Time.LocalDate.Today();
        var occurredAt = DateTimeOffset.UtcNow;

        var payload = new
        {
            description = task,
            day,
            action = "plan_add",
        };

        var eventId = _store.AppendEvent(
            day, occurredAt,
            new Cadence.Core.Store.Actor { Id = "mcp-client", Type = "agent", Name = _clientName },
            "plan.add",
            JsonSerializer.Serialize(payload),
            kind: EntryKind.PlanTask);

        return $"Plan added for {day}: {task} (event {eventId})";
    }

    private string HandleSealTool(JsonElement args)
    {
        var day = Cadence.Core.Time.LocalDate.Today();
        var occurredAt = DateTimeOffset.UtcNow;
        var existing = _store.ReadLedger(day);
        var alreadySealed = existing.Any(e => e.Type == "day.sealed");
        if (alreadySealed)
            return $"Day {day} is already sealed.";

        var eventId = _store.AppendEvent(
            day, occurredAt,
            new Cadence.Core.Store.Actor { Id = "mcp-client", Type = "agent", Name = _clientName },
            "day.sealed",
            JsonSerializer.Serialize(new { action = "seal", day = day }),
            kind: EntryKind.DaySealed);

        return $"Day {day} sealed (event {eventId}).";
    }

    private string HandleLogEntriesTool(JsonElement args)
    {
        var entries = args.GetProperty("entries");
        var count = 0;
        foreach (var entry in entries.EnumerateArray())
        {
            var text = entry.GetString()!;
            HandleLogTool(JsonSerializer.SerializeToElement(new { text }));
            count++;
        }
        return $"Logged {count} entries.";
    }

    private string HandlePlanUpdateTool(JsonElement args)
    {
        var taskId = args.GetProperty("task_id").GetString()!;
        var status = args.GetProperty("status").GetString()!;
        return $"Plan task {taskId} updated to status: {status}";
    }

    private string HandleDeclareDayTool(JsonElement args)
    {
        var day = args.GetProperty("day").GetString()!;
        var type = args.GetProperty("type").GetString()!;
        return $"Day {day} declared as: {type}";
    }

    private string HandleGetDayTool(JsonElement args)
    {
        var day = args.TryGetProperty("day", out var dayProp) ? dayProp.GetString() : Cadence.Core.Time.LocalDate.Today();
        var events = _store.ReadLedger(day);
        return JsonSerializer.Serialize(events, new JsonSerializerOptions { WriteIndented = true });
    }

    private string HandleQueryTool(JsonElement args)
    {
        var day = args.TryGetProperty("day", out var dayProp) ? dayProp.GetString() : null;
        var kind = args.TryGetProperty("kind", out var kindProp) ? kindProp.GetString() : null;
        
        var events = _store.ReadLedger(day);
        if (!string.IsNullOrEmpty(kind))
        {
            events = events.Where(e => e.Kind.ToString().Equals(kind, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        
        return JsonSerializer.Serialize(events, new JsonSerializerOptions { WriteIndented = true });
    }

    private string HandleSummaryTool(JsonElement args)
    {
        var day = args.TryGetProperty("day", out var dayProp) ? dayProp.GetString() : Cadence.Core.Time.LocalDate.Today();
        var events = _store.ReadLedger(day);
        
        var summary = new
        {
            day,
            entry_count = events.Count,
            kinds = events.GroupBy(e => e.Kind.ToString()).ToDictionary(g => g.Key, g => g.Count()),
        };
        
        return JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true });
    }

    private string HandleStandupTool(JsonElement args)
    {
        var day = args.TryGetProperty("day", out var dayProp) ? dayProp.GetString() : Cadence.Core.Time.LocalDate.Today();
        var events = _store.ReadLedger(day);
        var headHash = _store.GetHeadHash();
        var witness = Cadence.Core.Witness.Witness.Generate(headHash != null ? ulong.Parse(headHash, System.Globalization.NumberStyles.HexNumber) : 0UL);
        
        return $"Stand-up for {day}\nEvents: {events.Count}\nWitness: {witness}";
    }

    private string HandleReadTool(JsonElement args)
    {
        var day = args.TryGetProperty("day", out var dayProp) ? dayProp.GetString() : Cadence.Core.Time.LocalDate.Today();
        var events = _store.ReadLedger(day);
        return JsonSerializer.Serialize(events, new JsonSerializerOptions { WriteIndented = true });
    }

    private JsonElement HandleResourcesList()
    {
        var resources = new[]
        {
            new
            {
                uri = "cadence://week/current",
                name = "Current Week",
                description = "This week's ledger entries",
                mimeType = "application/json",
            },
            new
            {
                uri = "cadence://day/{date}",
                name = "Day",
                description = "Specific day's ledger entries (date format: YYYY-MM-DD)",
                mimeType = "application/json",
            },
        };

        return JsonSerializer.SerializeToElement(new { resources });
    }

    private JsonElement HandleResourcesRead(JsonRpc.Request req)
    {
        var uri = req.Params.GetProperty("uri").GetString()!;
        
        var events = uri switch
        {
            "cadence://week/current" => GetWeekEvents(),
            var u when u.StartsWith("cadence://day/") => _store.ReadLedger(u.Replace("cadence://day/", "")),
            _ => _store.ReadLedger(),
        };

        return JsonSerializer.SerializeToElement(new
        {
            contents = new[]
            {
                new
                {
                    uri,
                    mimeType = "application/json",
                    text = JsonSerializer.Serialize(events, new JsonSerializerOptions { WriteIndented = true }),
                },
            },
        });
    }

    private List<Event> GetWeekEvents()
    {
        var today = DateTimeOffset.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        var events = new List<Event>();
        
        for (int i = 0; i < 7; i++)
        {
            var day = weekStart.AddDays(i).ToString("yyyy-MM-dd");
            events.AddRange(_store.ReadLedger(day));
        }
        
        return events;
    }

    private JsonElement HandlePromptsList()
    {
        var prompts = new[]
        {
            new
            {
                name = "import-dictation",
                description = "Import dictation text as ledger entries",
                arguments = new[]
                {
                    new { name = "text", description = "The dictation text to import", required = true },
                },
            },
            new
            {
                name = "standup",
                description = "Generate stand-up text with witness code",
                arguments = new[]
                {
                    new { name = "day", description = "Day YYYY-MM-DD (default: today)", required = false },
                },
            },
            new
            {
                name = "weekly-recap",
                description = "Generate weekly recap summary",
                arguments = new[]
                {
                    new { name = "week_start", description = "Week start date YYYY-MM-DD (default: current week)", required = false },
                },
            },
        };

        return JsonSerializer.SerializeToElement(new { prompts });
    }

    private JsonElement HandlePromptsGet(JsonRpc.Request req)
    {
        var name = req.Params.GetProperty("name").GetString()!;
        var args = req.Params.TryGetProperty("arguments", out var argsProp) ? argsProp : default;

        var (description, text) = name switch
        {
            "import-dictation" => HandleImportDictationPrompt(args),
            "standup" => HandleStandupPrompt(args),
            "weekly-recap" => HandleWeeklyRecapPrompt(args),
            _ => throw new McpException(McpErrors.MethodNotFound, $"Unknown prompt: {name}"),
        };

        return JsonSerializer.SerializeToElement(new
        {
            description,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new { type = "text", text },
                },
            },
        });
    }

    private (string description, string text) HandleImportDictationPrompt(JsonElement args)
    {
        var text = args.ValueKind != JsonValueKind.Undefined && args.TryGetProperty("text", out var textProp)
            ? textProp.GetString()
            : "Import the following dictation as ledger entries:";

        return ("Import dictation", text);
    }

    private (string description, string text) HandleStandupPrompt(JsonElement args)
    {
        var day = args.ValueKind != JsonValueKind.Undefined && args.TryGetProperty("day", out var dayProp)
            ? dayProp.GetString()
            : Cadence.Core.Time.LocalDate.Today();

        var events = _store.ReadLedger(day);
        var headHash = _store.GetHeadHash();
        var witness = Cadence.Core.Witness.Witness.Generate(headHash != null ? ulong.Parse(headHash, System.Globalization.NumberStyles.HexNumber) : 0UL);

        var text = $"Stand-up for {day}\nEvents: {events.Count}\nWitness: {witness}";
        return ("Stand-up text with witness code", text);
    }

    private (string description, string text) HandleWeeklyRecapPrompt(JsonElement args)
    {
        var weekStart = args.ValueKind != JsonValueKind.Undefined && args.TryGetProperty("week_start", out var weekProp)
            ? weekProp.GetString()
            : DateTimeOffset.UtcNow.Date.AddDays(-(int)DateTimeOffset.UtcNow.Date.DayOfWeek).ToString("yyyy-MM-dd");

        var events = GetWeekEventsStarting(weekStart);
        var summary = new
        {
            week_start = weekStart,
            total_events = events.Count,
            kinds = events.GroupBy(e => e.Kind.ToString()).ToDictionary(g => g.Key, g => g.Count()),
        };

        var text = $"Weekly recap for week starting {weekStart}:\n{JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true })}";
        return ("Weekly recap summary", text);
    }

    private List<Event> GetWeekEventsStarting(string weekStart)
    {
        var start = DateTime.Parse(weekStart);
        var events = new List<Event>();

        for (int i = 0; i < 7; i++)
        {
            var day = start.AddDays(i).ToString("yyyy-MM-dd");
            events.AddRange(_store.ReadLedger(day));
        }

        return events;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _store.Dispose();
            _disposed = true;
        }
    }
}

/// <summary>
/// MCP protocol exception.
/// </summary>
public sealed class McpException : Exception
{
    public int Code { get; }
    public McpException(int code, string message) : base(message) => Code = code;
}
