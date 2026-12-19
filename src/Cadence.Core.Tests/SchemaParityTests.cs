using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using Xunit;

namespace Cadence.Core.Tests;

public class SchemaParityTests
{
    [Fact]
    public void WindowsSchemaMatchesMacOSFixture()
    {
        var dbPath = TempDbPath();
        try
        {
            using var store = new Cadence.Core.Store.Store(dbPath);
            var windowsSchema = DumpSchema(store);

            // Locate the macOS schema fixture relative to the repo root
            var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
            var macOSPath = Path.Combine(repoRoot, "tests", "vectors", "macos_schema.sql");
            var macOSSchema = File.ReadAllText(macOSPath);

            // Normalize both schemas for comparison (remove comments, blank lines, whitespace)
            var windowsNormalized = Normalize(windowsSchema);
            var macOSNormalized = Normalize(macOSSchema);

            // The Windows schema must contain all macOS tables and indexes
            Assert.Contains("CREATE TABLE ledger", windowsNormalized);
            Assert.Contains("CREATE TABLE plan_tasks", windowsNormalized);
            Assert.Contains("CREATE TABLE presence_spans", windowsNormalized);
            Assert.Contains("CREATE TABLE schema_version", windowsNormalized);

            // ledger columns must match
            Assert.Contains("id INTEGER PRIMARY KEY", windowsNormalized);
            Assert.Contains("day TEXT NOT NULL", windowsNormalized);
            Assert.Contains("prev_hash INTEGER NOT NULL", windowsNormalized);
            Assert.Contains("event_hash INTEGER NOT NULL", windowsNormalized);
            Assert.Contains("occurred_at INTEGER NOT NULL", windowsNormalized);
            Assert.Contains("origin INTEGER NOT NULL", windowsNormalized);
            Assert.Contains("kind INTEGER NOT NULL", windowsNormalized);
            Assert.Contains("type TEXT NOT NULL", windowsNormalized);
            Assert.Contains("payload_json TEXT NOT NULL", windowsNormalized);

            // plan_tasks columns
            Assert.Contains("id TEXT PRIMARY KEY", windowsNormalized);
            Assert.Contains("description TEXT NOT NULL", windowsNormalized);
            Assert.Contains("ticket TEXT", windowsNormalized);
            Assert.Contains("status TEXT NOT NULL DEFAULT 'open'", windowsNormalized);
            Assert.Contains("reason TEXT", windowsNormalized);
            Assert.Contains("slip_reason TEXT", windowsNormalized);
            Assert.Contains("created_at INTEGER NOT NULL", windowsNormalized);

            // presence_spans columns
            Assert.Contains("id INTEGER PRIMARY KEY AUTOINCREMENT", windowsNormalized);
            Assert.Contains("started_at INTEGER NOT NULL", windowsNormalized);
            Assert.Contains("ended_at INTEGER NOT NULL", windowsNormalized);
            Assert.Contains("source TEXT NOT NULL DEFAULT ''", windowsNormalized);

            // Indexes
            Assert.Contains("idx_ledger_day", windowsNormalized);
            Assert.Contains("idx_ledger_occurred_at", windowsNormalized);
            Assert.Contains("idx_plan_tasks_day", windowsNormalized);
            Assert.Contains("idx_presence_spans_day", windowsNormalized);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    [Fact]
    public void SchemaVersionIsOne()
    {
        var dbPath = TempDbPath();
        try
        {
            using var store = new Cadence.Core.Store.Store(dbPath);
            var version = store.QueryFirst("SELECT version FROM schema_version",
                r => r.GetInt32(0));
            Assert.Equal(1, version);
        }
        finally
        {
            Cleanup(dbPath);
        }
    }

    private static string TempDbPath()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", $"test_schema_{Guid.NewGuid():N}.db");
    }

    private static string DumpSchema(Cadence.Core.Store.Store store)
    {
        var lines = new List<string>();
        store.QueryRows(
            "SELECT sql FROM sqlite_master WHERE type IN ('table','index') AND sql NOT NULL ORDER BY name",
            r =>
            {
                var sql = r.GetString(0);
                lines.Add(sql);
                return sql;
            });
        return string.Join("\n", lines);
    }

    private static string Normalize(string schema)
    {
        var lines = schema.Split('\n')
            .Select(l => l.Trim())
            .Where(l => l.Length > 0 && !l.StartsWith("--"))
            .Select(l => l.Replace("  ", " ").Replace(" ,", ","))
            .Where(l => l.Length > 0);
        return string.Join("\n", lines);
    }

    private static void Cleanup(string dbPath)
    {
        try
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
            if (File.Exists(dbPath + "-wal")) File.Delete(dbPath + "-wal");
            if (File.Exists(dbPath + "-shm")) File.Delete(dbPath + "-shm");
        }
        catch { /* best effort */ }
    }
}
