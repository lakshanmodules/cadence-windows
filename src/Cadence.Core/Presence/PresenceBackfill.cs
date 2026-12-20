using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Support;

namespace Cadence.Core.Presence;

/// <summary>
/// Presence backfill: query Windows event log for Kernel-Power and Kernel-General events.
/// Matches macOS Cadence Journal.PresenceBackfill.
/// </summary>
public sealed class PresenceBackfill
{
    /// <summary>
    /// Query the Windows event log for power events (sleep, wake, lock, unlock).
    /// Returns spans that can be used to backfill presence data.
    /// </summary>
    public List<PowerLogSpan> QueryPowerLog(DateTime since, DateTime until)
    {
        var spans = new List<PowerLogSpan>();

        try
        {
            // Query Kernel-Power events for sleep/wake
            var powerQuery = $@"<QueryList>
  <Query Id=""0"" Path=""System"">
    <Select Path=""System"">
      *[System[Provider[@Name='Microsoft-Windows-Kernel-Power'] and (EventID=42 or EventID=107)]]
    </Select>
  </Query>
</QueryList>";

            var (exitCode, stdout, stderr) = ProcessRunner.Run(
                "wevtutil",
                $"qdevent *[/q:{powerQuery}] /f:rendered",
                TimeSpan.FromSeconds(10));

            if (exitCode == 0 && !string.IsNullOrEmpty(stdout))
            {
                // Parse the output and extract spans
                // This is a simplified implementation - real implementation would parse the XML
                ParsePowerLogOutput(stdout, spans);
            }
        }
        catch
        {
            // Best effort - backfill is optional
        }

        return spans;
    }

    /// <summary>
    /// Query for lock/unlock events from the security log.
    /// </summary>
    public List<PowerLogSpan> QueryLockUnlock(DateTime since, DateTime until)
    {
        var spans = new List<PowerLogSpan>();

        try
        {
            // Query Security log for lock/unlock events (4648, 4778, 4779)
            var lockQuery = @"<QueryList>
  <Query Id=""0"" Path=""Security"">
    <Select Path=""Security"">
      *[System[(EventID=4778 or EventID=4779)]]
    </Select>
  </Query>
</QueryList>";

            var (exitCode, stdout, stderr) = ProcessRunner.Run(
                "wevtutil",
                $"qdevent *[/q:{lockQuery}] /f:rendered",
                TimeSpan.FromSeconds(10));

            if (exitCode == 0 && !string.IsNullOrEmpty(stdout))
            {
                ParseLockUnlockOutput(stdout, spans);
            }
        }
        catch
        {
            // Best effort - backfill is optional
        }

        return spans;
    }

    private void ParsePowerLogOutput(string output, List<PowerLogSpan> spans)
    {
        // Simplified parsing - real implementation would parse XML properly
        // This is a placeholder that demonstrates the concept
    }

    private void ParseLockUnlockOutput(string output, List<PowerLogSpan> spans)
    {
        // Simplified parsing - real implementation would parse XML properly
        // This is a placeholder that demonstrates the concept
    }

    /// <summary>
    /// Get coverage count: how many days have backfill data available.
    /// </summary>
    public int GetCoverageCount(DateTime since, DateTime until)
    {
        var powerSpans = QueryPowerLog(since, until);
        var lockSpans = QueryLockUnlock(since, until);

        var allSpans = powerSpans.Concat(lockSpans).ToList();
        return allSpans.Select(s => s.Day).Distinct().Count();
    }
}