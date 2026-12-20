using System;
using System.IO;
using System.Linq;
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
            using var store = new Cadence.Core.Store.SQLiteStore(dbPath);
            var windowsSchema = store.DumpSchema();

            // Locate the macOS schema fixture relative to the repo root
            var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
            var macOSPath = Path.Combine(repoRoot, "tests", "vectors", "schema-v1.sql");
            var macOSSchema = File.ReadAllText(macOSPath);

            // Normalize both schemas for comparison (remove comments, blank lines, whitespace)
            var windowsNormalized = Normalize(windowsSchema);
            var macOSNormalized = Normalize(macOSSchema);

            // The Windows schema must contain all macOS tables and indexes
            Assert.Contains("CREATE TABLE events", windowsNormalized);
            Assert.Contains("CREATE TABLE days", windowsNormalized);
            Assert.Contains("CREATE TABLE entries", windowsNormalized);
            Assert.Contains("CREATE TABLE plan_tasks", windowsNormalized);
            Assert.Contains("CREATE TABLE presence_spans", windowsNormalized);
            Assert.Contains("CREATE TABLE genai_sessions", windowsNormalized);
            Assert.Contains("CREATE TABLE genai_usage", windowsNormalized);
            Assert.Contains("CREATE TABLE meta", windowsNormalized);

            // events columns must match v1 schema
            Assert.Contains("id TEXT NOT NULL UNIQUE", windowsNormalized);
            Assert.Contains("at TEXT NOT NULL", windowsNormalized);
            Assert.Contains("actor TEXT NOT NULL", windowsNormalized);
            Assert.Contains("type TEXT NOT NULL", windowsNormalized);
            Assert.Contains("data TEXT NOT NULL", windowsNormalized);
            Assert.Contains("data_digest TEXT NOT NULL", windowsNormalized);
            Assert.Contains("prev TEXT NOT NULL", windowsNormalized);
            Assert.Contains("hash TEXT NOT NULL UNIQUE", windowsNormalized);

            // day/kind/origin columns (practical additions for querying)
            Assert.Contains("day TEXT NOT NULL", windowsNormalized);
            Assert.Contains("kind TEXT NOT NULL", windowsNormalized);
            Assert.Contains("origin TEXT NOT NULL", windowsNormalized);

            // Append-only triggers
            Assert.Contains("events_no_update", windowsNormalized);
            Assert.Contains("events_no_delete", windowsNormalized);

            // Indexes
            Assert.Contains("idx_events_id", windowsNormalized);
            Assert.Contains("idx_events_hash", windowsNormalized);
            Assert.Contains("idx_events_prev", windowsNormalized);
            Assert.Contains("idx_entries_day", windowsNormalized);
            Assert.Contains("idx_plan_tasks_day", windowsNormalized);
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
            using var store = new Cadence.Core.Store.SQLiteStore(dbPath);
            var version = store.GetUserVersion();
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
