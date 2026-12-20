using System;
using System.Text;

namespace Cadence.Core.Proof;

/// <summary>
/// Human-readable rendering of a proof file, shown on the Proof screen.
/// Matches macOS Cadence Proof.ProofText.
/// </summary>
public static class ProofText
{
    /// <summary>
    /// Render a proof file as human-readable text.
    /// </summary>
    public static string Render(string proofJson)
    {
        var sb = new StringBuilder();

        try
        {
            var proof = System.Text.Json.JsonSerializer.Deserialize<ProofExport.ProofFile>(proofJson,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (proof == null)
            {
                sb.AppendLine("Proof file could not be read.");
                return sb.ToString();
            }

            sb.AppendLine("Cadence Proof — cadence.proof/1");
            sb.AppendLine(new string('-', 40));
            sb.AppendLine();

            sb.AppendLine("Range:");
            sb.AppendLine($"  From: {proof.RangeFrom ?? "—"}");
            sb.AppendLine($"  To:   {proof.RangeTo ?? "—"}");
            sb.AppendLine();

            sb.AppendLine("Chain:");
            sb.AppendLine($"  Genesis hash: {proof.GenesisHash}");
            sb.AppendLine($"  Chain hash:   {proof.ChainHash}");
            sb.AppendLine($"  Entries:      {proof.EntryCount}");
            sb.AppendLine();

            sb.AppendLine("Entries:");
            for (int i = 0; i < proof.Entries.Count; i++)
            {
                var e = proof.Entries[i];
                sb.AppendLine($"  [{i}] {e.Day} | {e.Origin} | {e.Kind}");
                if (!string.IsNullOrEmpty(e.Ticket))
                    sb.AppendLine($"       Ticket: {e.Ticket}");
                if (!string.IsNullOrEmpty(e.Payload))
                    sb.AppendLine($"       Payload: {e.Payload}");
            }

            sb.AppendLine();
            sb.AppendLine($"Generated: {proof.GeneratedAt}");
            sb.AppendLine();
            sb.AppendLine("What your manager sees:");
            sb.AppendLine($"  {proof.EntryCount} item(s) exported across {proof.RangeFrom ?? "—"} to {proof.RangeTo ?? "—"}.");
            sb.AppendLine("Nothing leaves this machine unless you choose to export.");
        }
        catch (Exception ex)
        {
            sb.AppendLine($"Proof could not be rendered: {ex.Message}");
        }

        return sb.ToString();
    }
}
