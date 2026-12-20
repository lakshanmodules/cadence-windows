using System;
using System.Collections.Generic;
using System.Linq;

namespace Cadence.Core.Findings;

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

    public static List<Finding> Analyze(string day,
        List<Cadence.Core.Store.Event> events)
    {
        var findings = new List<Finding>();

        // missing_logout: day has activity events but no day.sealed event
        var hasActivity = events.Any(e => e.Kind == Cadence.Core.EntryKind.Activity);
        var hasSeal = events.Any(e => e.Type == Cadence.Core.Ledger.EventPayload.DaySeal);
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
        var planAdded = events.Count(e => e.Type == Cadence.Core.Ledger.EventPayload.PlanAdd);
        var planResolved = events.Count(e => e.Type == Cadence.Core.Ledger.EventPayload.TaskResolve);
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
