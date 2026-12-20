using System;
using System.Collections.Generic;
using FindingEngine = Cadence.Core.Findings.Findings;
using Cadence.Core.Ledger;
using Event = Cadence.Core.Store.Event;
using Xunit;

namespace Cadence.Core.Tests;

public class FindingsTests
{
    private static Event ActivityEvent(string day, string type = "entry.created")
    {
        return new Event
        {
            Id = "1",
            Day = day,
            Prev = "",
            Hash = "",
            At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
            Origin = Cadence.Core.EntryOrigin.Self,
            Kind = Cadence.Core.EntryKind.Activity,
            Type = type,
            PayloadJson = "{}",
        };
    }

    private static Event PlanTaskEvent(string day, string type = "plan.add")
    {
        return new Event
        {
            Id = "2",
            Day = day,
            Prev = "",
            Hash = "",
            At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
            Origin = Cadence.Core.EntryOrigin.Self,
            Kind = Cadence.Core.EntryKind.PlanTask,
            Type = type,
            PayloadJson = "{}",
        };
    }

    private static Event GenAiEvent(string day, string type = "genai.session")
    {
        return new Event
        {
            Id = "3",
            Day = day,
            Prev = "",
            Hash = "",
            At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
            Origin = Cadence.Core.EntryOrigin.Agent,
            Kind = Cadence.Core.EntryKind.GenAI,
            Type = type,
            PayloadJson = "{}",
        };
    }

    private static Event TaskResolveEvent(string day)
    {
        return new Event
        {
            Id = "4",
            Day = day,
            Prev = "",
            Hash = "",
            At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
            Origin = Cadence.Core.EntryOrigin.Self,
            Kind = Cadence.Core.EntryKind.Activity,
            Type = "task.resolve",
            PayloadJson = "{}",
        };
    }

    [Fact]
    public void MissingLogoutDetectedWhenActivityHasNoSeal()
    {
        var events = new List<Event> { ActivityEvent("2026-10-01") };
        var findings = FindingEngine.Analyze("2026-10-01", events);

        Assert.Single(findings);
        Assert.Equal("missing_logout", findings[0].Type);
        Assert.Equal("warn", findings[0].Severity);
        Assert.Contains("never sealed", findings[0].Message);
    }

    [Fact]
    public void NoMissingLogoutWhenDayIsSealed()
    {
        var events = new List<Event>
        {
            ActivityEvent("2026-10-01"),
            new Event
            {
                Id = "5",
                Day = "2026-10-01",
                Prev = "",
                Hash = "",
                At = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero).ToString("o"),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.seal",
                PayloadJson = "{}",
            },
        };
        var findings = FindingEngine.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "missing_logout");
    }

    [Fact]
    public void GenAiMismatchDetectedWhenOver15Percent()
    {
        // 2 GenAI events out of 10 total = 20%, exceeds 15%
        var events = new List<Event>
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
            new Event
            {
                Id = "11",
                Day = "2026-10-01",
                Prev = "",
                Hash = "",
                At = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero).ToString("o"),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.seal",
                PayloadJson = "{}",
            },
        };
        var findings = FindingEngine.Analyze("2026-10-01", events);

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
        var events = new List<Event>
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
        var findings = FindingEngine.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "genai_mismatch");
    }

    [Fact]
    public void PlanOverflowDetectedOnSealedDay()
    {
        var events = new List<Event>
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
            new Event
            {
                Id = "6",
                Day = "2026-10-01",
                Prev = "",
                Hash = "",
                At = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero).ToString("o"),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.seal",
                PayloadJson = "{}",
            },
        };
        var findings = FindingEngine.Analyze("2026-10-01", events);

        Assert.Single(findings);
        Assert.Equal("plan_overflow", findings[0].Type);
        Assert.Contains("3 plan task(s)", findings[0].Message);
    }

    [Fact]
    public void NoPlanOverflowWhenAllResolved()
    {
        var events = new List<Event>
        {
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            TaskResolveEvent("2026-10-01"),
            TaskResolveEvent("2026-10-01"),
            new Event
            {
                Id = "5",
                Day = "2026-10-01",
                Prev = "",
                Hash = "",
                At = new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero).ToString("o"),
                Origin = Cadence.Core.EntryOrigin.Self,
                Kind = Cadence.Core.EntryKind.Activity,
                Type = "day.seal",
                PayloadJson = "{}",
            },
        };
        var findings = FindingEngine.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "plan_overflow");
    }

    [Fact]
    public void NoPlanOverflowWhenDayNotSealed()
    {
        var events = new List<Event>
        {
            PlanTaskEvent("2026-10-01", "plan.add"),
            PlanTaskEvent("2026-10-01", "plan.add"),
            // Not sealed
        };
        var findings = FindingEngine.Analyze("2026-10-01", events);

        Assert.DoesNotContain(findings, f => f.Type == "plan_overflow");
    }

    [Fact]
    public void EmptyDayProducesNoFindings()
    {
        var findings = FindingEngine.Analyze("2026-10-01", new List<Event>());
        Assert.Empty(findings);
    }
}
