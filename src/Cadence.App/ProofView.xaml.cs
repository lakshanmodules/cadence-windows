using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using Cadence.Core;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Proof;
using Cadence.Core.Store;
using Cadence.Core.Time;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.App;

/// <summary>
/// Proof view — coverage, manager sees, witness codes, export and verify.
/// Matches macOS CadenceUI/Proof/ProofView.swift.
/// </summary>
public partial class ProofView : UserControl
{
    private readonly StoreDb _store;
    private string _today => Cadence.Core.Time.LocalDate.TodayIn(TimeZoneInfo.Local);

    public ProofView(StoreDb store)
    {
        InitializeComponent();
        _store = store;
        Refresh();
    }

    public void Refresh()
    {
        var now = DateTimeOffset.UtcNow;
        var context = DayContextReader.Read(_store, null, now);
        var events = _store.ReadLedger();

        var items = context.Found;
        var merged = items.Count(e => e.Kind == EntryKind.PullRequest);
        var sealedDays = events.Count(e => e.Type == "day.seal");
        var planTasks = items.Count(e => e.Kind == EntryKind.PlanTask);
        var donePlan = items.Count(e => e.Kind == EntryKind.PlanTask && e.Status == EntryStatus.Accepted);
        var codes = events.Count(e => e.Type == "witness.checkpoint");

        // Coverage card
        CoverageValue.Text = sealedDays > 0 ? sealedDays.ToString() : "—";
        CoverageSentence.Text = sealedDays > 0
            ? $"{sealedDays} workday{(sealedDays != 1 ? "s" : "")} sealed"
            : "Sealed workdays this week";
        CoverageComparison.Text = planTasks > 0
            ? $"{donePlan} of {planTasks} plan tasks done"
            : "Plan tasks this week";

        // Manager sees card
        var pct = planTasks > 0 ? (int)(donePlan * 100.0 / planTasks) : 0;
        ManagerValue.Text = planTasks > 0 ? $"{pct}%" : "—";
        ManagerComparison.Text = planTasks > 0
            ? $"{donePlan} of {planTasks} plan tasks complete"
            : "Plan tasks this week";

        // Codes card
        CodesValue.Text = codes > 0 ? codes.ToString() : "—";
        CodesSentence.Text = codes > 0
            ? $"Witness code{(codes != 1 ? "s" : "")} this week"
            : "Witness codes this week";

        // Leaves card
        LeavesValue.Text = "—";

        // Hide outcome block by default
        OutcomeBlock.Visibility = Visibility.Collapsed;
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var events = _store.ReadLedger();
            var from = events.Count > 0 ? events.Min(e => e.Day) : _today;
            var to = events.Count > 0 ? events.Max(e => e.Day) : _today;

            var exporter = new ProofExport();
            var json = exporter.Export(events, from, to);

            // Save to a file in the data directory
            var dataDir = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Cadence");
            Directory.CreateDirectory(dataDir);
            var proofPath = System.IO.Path.Combine(dataDir, $"cadence.proof-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}.json");
            File.WriteAllText(proofPath, json);

            // Verify the exported proof
            var valid = exporter.Verify(json);

            OutcomeBlock.Visibility = Visibility.Visible;
            OutcomeHead.Text = valid ? "Proof exported and verified" : "Proof exported but verification failed";
            OutcomeBody.Text = valid
                ? $"Chain is intact. {events.Count} event(s) exported to {System.IO.Path.GetFileName(proofPath)}."
                : "Verification failed — chain may be broken.";
            OutcomeBlock.Background = valid
                ? TodayView.FamilyBrush("ColorFamilyDelivery")
                : TodayView.FamilyBrush("ColorAccentDanger");
        }
        catch (Exception ex)
        {
            OutcomeBlock.Visibility = Visibility.Visible;
            OutcomeHead.Text = "Export failed";
            OutcomeBody.Text = ex.Message;
            OutcomeBlock.Background = TodayView.FamilyBrush("ColorAccentDanger");
        }
    }

    private void CheckFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Proof files (*.json)|*.json|All files (*.*)|*.*",
            Title = "Check a proof file",
        };
        if (dlg.ShowDialog() == true)
        {
            try
            {
                var json = File.ReadAllText(dlg.FileName);
                var verifier = ProofVerifier.Verify(json);

                OutcomeBlock.Visibility = Visibility.Visible;
                if (verifier.Valid)
                {
                    OutcomeHead.Text = "Proof verified — chain intact";
                    OutcomeBody.Text = $"{verifier.EntryCount} entry(ies), genesis {verifier.GenesisHash?.Substring(0, 8)}…, chain {verifier.ChainHash?.Substring(0, 8)}…";
                    OutcomeBlock.Background = TodayView.FamilyBrush("ColorFamilyDelivery");
                }
                else
                {
                    OutcomeHead.Text = "Proof verification failed";
                    OutcomeBody.Text = string.Join("; ", verifier.Reasons);
                    OutcomeBlock.Background = TodayView.FamilyBrush("ColorAccentDanger");
                }
            }
            catch (Exception ex)
            {
                OutcomeBlock.Visibility = Visibility.Visible;
                OutcomeHead.Text = "Cannot read proof file";
                OutcomeBody.Text = ex.Message;
                OutcomeBlock.Background = TodayView.FamilyBrush("ColorAccentDanger");
            }
        }
    }

    private void SeeSources_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Forms.MessageBox.Show(
            "Approved sources: GitHub, Claude Code transcripts, and any collector you configure in Settings.",
            "Approved sources",
            System.Windows.Forms.MessageBoxButtons.OK,
            System.Windows.Forms.MessageBoxIcon.Information);
    }

    private void CopyCode_Click(object sender, RoutedEventArgs e)
    {
        var events = _store.ReadLedger();
        var checkpoints = events.Where(e => e.Type == "witness.checkpoint").ToList();
        if (checkpoints.Count > 0)
        {
            var last = checkpoints[^1];
            var payload = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(last.PayloadJson);
            var code = payload.GetProperty("Code").GetString();
            System.Windows.Clipboard.SetText(code ?? string.Empty);
            Cadence.App.Notifications.Show("Cadence", $"Witness code {code} copied to clipboard.");
        }
        else
        {
            Cadence.App.Notifications.Show("Cadence", "No witness codes yet — seal a day first.");
        }
    }
}
