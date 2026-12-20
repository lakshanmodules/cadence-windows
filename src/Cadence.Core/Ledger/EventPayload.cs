using System;
using System.Collections.Generic;
using Event = Cadence.Core.Store.Event;

namespace Cadence.Core.Ledger;

/// <summary>
/// Event payload types for ledger events.
/// Matches macOS Cadence Ledger.EventPayload.
/// </summary>
public static class EventPayload
{
    public sealed class ActivityLogged
    {
        public string Description { get; set; } = string.Empty;
        public string? Ticket { get; set; }
        public string? Time { get; set; }
        public string? Duration { get; set; }
        public string[] Tags { get; set; } = Array.Empty<string>();
        public string? SourceLink { get; set; }
    }

    public sealed class PlanTaskAdded
    {
        public string TaskId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Ticket { get; set; }
        public bool IsSelfInitiated { get; set; }
    }

    public sealed class DaySealed
    {
        public string Day { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }

    public sealed class TaskSlipped
    {
        public string TaskId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public sealed class TaskDropped
    {
        public string TaskId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public static string Serialize<T>(T payload) => CanonicalJson.Serialize(payload);
    public static T? Deserialize<T>(string json) => CanonicalJson.Deserialize<T>(json);
}

/// <summary>
/// Findings engine: detects anomalies like missing logouts, mismatched GenAI usage.
/// Matches macOS Cadence Findings.Findings.
/// </summary>
public static class Findings
{
    public sealed class Finding
    {
        public string Day { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // missing_logout, genai_mismatch, plan_overflow
        public string Severity { get; set; } = "info"; // info, warn, error
        public string Message { get; set; } = string.Empty;
    }

    public static System.Collections.Generic.List<Finding> Analyze(string day,
        System.Collections.Generic.List<Event> events)
    {
        var findings = new System.Collections.Generic.List<Finding>();

        // missing_logout: day has activity events but no day.sealed event
        var hasActivity = events.Any(e => e.Kind == Cadence.Core.EntryKind.Activity);
        var hasSeal = events.Any(e => e.Type == "day.sealed");
        if (hasActivity && !hasSeal)
        {
            findings.Add(new Finding
            {
                Day = day,
                Type = "missing_logout",
                Severity = "warn",
                Message = "Activity recorded but the day was never sealed",
            });
        }

        // genai_mismatch: GenAI usage exceeds 15% of total entries
        var totalEntries = events.Count;
        if (totalEntries > 0)
        {
            var genaiEntries = events.Count(e => e.Kind == Cadence.Core.EntryKind.GenAI);
            var genaiPct = (double)genaiEntries / totalEntries * 100;
            if (genaiPct > 15.0)
            {
                findings.Add(new Finding
                {
                    Day = day,
                    Type = "genai_mismatch",
                    Severity = "warn",
                    Message = $"GenAI usage is {genaiPct:F1}%, exceeding the 15% threshold",
                });
            }
        }

        // plan_overflow: more plan tasks added than resolved on a sealed day
        var planAdded = events.Count(e => e.Type == "plan.add");
        var planResolved = events.Count(e => e.Type == "task.resolve");
        if (hasSeal && planAdded > planResolved && planAdded > 0)
        {
            var overflow = planAdded - planResolved;
            findings.Add(new Finding
            {
                Day = day,
                Type = "plan_overflow",
                Severity = "info",
                Message = $"{overflow} plan task(s) added but not resolved on a sealed day",
            });
        }

        return findings;
    }
}
