using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Xunit;

namespace Cadence.Core.Tests;

public class FindingsTests
{
    private static LedgerEvent ActivityEvent(string day, string type = "entry.created")
    {
        return new LedgerEvent
        {
            Id = 1,
            Day = day,
            PrevHash = 0,
            EventHash = 1,
            OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
            Origin = Cadence.Core.EntryOrigin.Self,
            Kind = Cadence.Core.EntryKind.Activity,
            Type = type,
            PayloadJson = "{}",
        };
    }

    private static LedgerEvent PlanTaskEvent(string day, string type = "plan.add")
    {
        return new LedgerEvent
        {
            Id = 2,
            Day = day,
            PrevHash = 0,
            EventHash = 2,
            OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
            Origin = Cadence.Core.EntryOrigin.Self,
            Kind = Cadence.Core.EntryKind.PlanTask,
            Type = type,
            PayloadJson = "{}",
        };
    }

    private static LedgerEvent GenAiEvent(string day, string type = "genai.session")
    {
        return new LedgerEvent
        {
            Id = 3,
            Day = day,
            PrevHash = 0,
            EventHash = 3,
            OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
            Origin = Cadence.Core.EntryOrigin.Agent,
            Kind = Cadence.Core.EntryKind.GenAI,
            Type = type,
            PayloadJson = "{}",
        };
    }

    private static LedgerEvent TaskResolveEvent(string day)
    {
        return new LedgerEvent
        {
            Id = 4,
            Day = day,
            PrevHash = 0,
            EventHash = 4,
            OccurredAt = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
            Origin = Cadence.Core.EntryOrigin.Self,
            Kind = Cadence.Core.EntryKind.Activity,
            Type = "task.resolve",
            PayloadJson = "{}",
        };
    }

    [Fact]
    public void MissingLogoutDetectedWhenActivityHasNoSeal()
    {
        var events = new List<LedgerEvent> { ActivityEvent("2026-10-01") };
        var findings = Findings.Analyze("2026-10-01", events);

        Assert.Single(findings);
        Assert.Equal("missing_logout", findings[0].Type);
        Assert.Equal("warn", findings[0].Severity);
        Assert.Contains("never sealed", findings[0].Message);
    }

    [Fact]
    public void NoMissingLogoutWhenDayIsSealed()
    {
        var events = new List<LedgerEvent>
        {
            ActivityEvent("2026-10-01"),
            new LedgerEvent
            {
                Id = 5,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 5,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.sealed",
                PayloadJson = "{}",
            },
        };
        var findings = Findings.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "missing_logout");
    }

    [Fact]
    public void GenAiMismatchDetectedWhenOver15Percent()
    {
        // 2 GenAI events out of 10 total = 20%, exceeds 15%
        var events = new List<LedgerEvent>
        {
            GenAiEvent("2026-10-01"),
            GenAiEvent("2026-10-01"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            new LedgerEvent
            {
                Id = 11,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 11,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.sealed",
                PayloadJson = "{}",
            },
        };
        var findings = Findings.Analyze("2026-10-01", events);

        // Should only have genai_mismatch, not missing_logout (day is sealed)
        var genAiFindings = findings.Where(f => f.Type == "genai_mismatch").ToList();
        Assert.Single(genAiFindings);
        Assert.Equal("genai_mismatch", genAiFindings[0].Type);
        Assert.Contains("18.2%", genAiFindings[0].Message);
    }

    [Fact]
    public void NoGenAiMismatchWhenUnder15Percent()
    {
        // 1 GenAI event out of 10 total = 10%, under 15%
        var events = new List<LedgerEvent>
        {
            GenAiEvent("2026-10-01"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
            ActivityEvent("2026-10-01", "entry.created"),
        };
        var findings = Findings.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "genai_mismatch");
    }

    [Fact]
    public void PlanOverflowDetectedOnSealedDay()
    {
        var events = new List<LedgerEvent>
        {
            // 5 plan tasks added
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            // Only 2 resolved
            TaskResolveEvent("2026-10-01"),
            TaskResolveEvent("2026-10-01"),
            // Day is sealed
            new LedgerEvent
            {
                Id = 6,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 6,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.sealed",
                PayloadJson = "{}",
            },
        };
        var findings = Findings.Analyze("2026-10-01", events);

        Assert.Single(findings);
        Assert.Equal("plan_overflow", findings[0].Type);
        Assert.Contains("3 plan task(s)", findings[0].Message);
    }

    [Fact]
    public void NoPlanOverflowWhenAllResolved()
    {
        var events = new List<LedgerEvent>
        {
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            TaskResolveEvent("2026-10-01"),
            TaskResolveEvent("2026-10-01"),
            new LedgerEvent
            {
                Id = 5,
                Day = "2026-10-01",
                PrevHash = 0,
                EventHash = 5,
                OccurredAt = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.sealed",
                PayloadJson = "{}",
            },
        };
        var findings = Findings.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "plan_overflow");
    }

    [Fact]
    public void NoPlanOverflowWhenDayNotSealed()
    {
        var events = new List<LedgerEvent>
        {
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            // Not sealed
        };
        var findings = Findings.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "plan_overflow");
    }

    [Fact]
    public void EmptyDayProducesNoFindings()
    {
        var findings = Findings.Analyze("2026-10-01", new List<LedgerEvent>());
        Assert.Empty(findings);
    }
}
