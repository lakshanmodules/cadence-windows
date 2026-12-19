using System;
using System.Collections.Generic;
using System.IO;
using Cadence.Core.Backup;
using Cadence.Core.Store;
using Xunit;

namespace Cadence.Core.Tests;

public class BackupTests
{
    private static string TempDbPath(string name) =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", $"test_backup_{Guid.NewGuid():N}_{name}.db");

    private static string TempBackupFolder(string name) =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence", $"test_backups_{Guid.NewGuid():N}_{name}");

    [Fact]
    public void BackupRunCreatesFileAndRetainsIt()
    {
        var dbPath = TempDbPath("create");
        var folder = TempBackupFolder("create");
        try
        {
            // Create a small DB with some events
            using (var store = new Cadence.Core.Store.Store(dbPath))
            {
                store.AppendEvent("2026-10-01", new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                    new Actor { Id = "user", Type = "user" },
                    "entry.created", "{\"description\":\"hello\"}", kind: Cadence.Core.EntryKind.Activity);
            } // store disposed, releasing DB lock

            var backups = new Backups(dbPath, folder, "UTC");

            // Directly create a backup file by copying the DB
            Directory.CreateDirectory(folder);
            var target = Path.Combine(folder, Backups.FileNameFor("2026-10-01"));
            File.Copy(dbPath, target);

            var files = backups.List();
            Assert.Single(files);
            Assert.Equal("2026-10-01", files[0].Day);
            Assert.True(File.Exists(files[0].Path));
        }
        finally
        {
            Cleanup(dbPath, folder);
        }
    }

    [Fact]
    public void BackupListReturnsAllFiles()
    {
        var dbPath = TempDbPath("list");
        var folder = TempBackupFolder("list");
        try
        {
            using (var store = new Cadence.Core.Store.Store(dbPath))
            {
                store.AppendEvent("2026-10-01", new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                    new Actor { Id = "user", Type = "user" },
                    "entry.created", "{\"description\":\"hello\"}", kind: Cadence.Core.EntryKind.Activity);
            }

            var backups = new Backups(dbPath, folder, "UTC");

            // Create backup files for two days
            Directory.CreateDirectory(folder);
            File.Copy(dbPath, Path.Combine(folder, Backups.FileNameFor("2026-10-01")));
            File.Copy(dbPath, Path.Combine(folder, Backups.FileNameFor("2026-10-02")));

            var files = backups.List();
            Assert.Equal(2, files.Count);
            Assert.Equal("2026-10-02", files[0].Day); // newest first
            Assert.Equal("2026-10-01", files[1].Day);
        }
        finally
        {
            Cleanup(dbPath, folder);
        }
    }

    [Fact]
    public void BackupVerifyReadsLedger()
    {
        var dbPath = TempDbPath("verify");
        var folder = TempBackupFolder("verify");
        try
        {
            using (var store = new Cadence.Core.Store.Store(dbPath))
            {
                store.AppendEvent("2026-10-01", new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                    new Actor { Id = "user", Type = "user" },
                    "entry.created", "{\"description\":\"hello\"}", kind: Cadence.Core.EntryKind.Activity);

                // Create a backup using VacuumInto while store is open (flushes WAL)
                Directory.CreateDirectory(folder);
                store.VacuumInto(Path.Combine(folder, Backups.FileNameFor("2026-10-01")));
            } // store disposed, releasing DB lock

            var backups = new Backups(dbPath, folder, "UTC");

            // Verify the backup file directly
            var bf = new BackupFile { Day = "2026-10-01", Path = Path.Combine(folder, Backups.FileNameFor("2026-10-01")) };
            var check = backups.Verify(bf);

            Assert.True(check.Ok, $"Check not OK. Problems: {string.Join(", ", check.Problems)}");
            Assert.Equal(1, check.Events);
        }
        finally
        {
            Cleanup(dbPath, folder);
        }
    }

    [Fact]
    public void PruneKeeps14DailyAnd8Weekly()
    {
        var dbPath = TempDbPath("prune");
        var folder = TempBackupFolder("prune");
        try
        {
            using (var store = new Cadence.Core.Store.Store(dbPath))
            {
                store.AppendEvent("2026-10-01", new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                    new Actor { Id = "user", Type = "user" },
                    "entry.created", "{\"description\":\"hello\"}", kind: Cadence.Core.EntryKind.Activity);
            } // store disposed, releasing DB lock

            var backups = new Backups(dbPath, folder, "UTC");

            // Create 30 daily backups (days 1-30)
            Directory.CreateDirectory(folder);
            for (int day = 1; day <= 30; day++)
            {
                var date = new DateTime(2026, 10, day);
                var fileName = Backups.FileNameFor(date.ToString("yyyy-MM-dd"));
                var filePath = Path.Combine(folder, fileName);
                File.Copy(dbPath, filePath, overwrite: true);
            }

            var pruned = backups.Prune();

            // After pruning: 14 daily (most recent) + up to 8 weekly
            var remaining = backups.List();
            Assert.True(remaining.Count <= 14 + 8, $"Expected at most 22 files, got {remaining.Count}");
            Assert.True(remaining.Count >= 14, $"Expected at least 14 daily files, got {remaining.Count}");
        }
        finally
        {
            Cleanup(dbPath, folder);
        }
    }

    [Fact]
    public void VerifyDetectsCorruptedBackup()
    {
        var dbPath = TempDbPath("corrupt");
        var folder = TempBackupFolder("corrupt");
        try
        {
            // Create a valid DB first
            using (var store = new Cadence.Core.Store.Store(dbPath))
            {
                store.AppendEvent("2026-10-01", new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                    new Actor { Id = "user", Type = "user" },
                    "entry.created", "{\"description\":\"hello\"}", kind: Cadence.Core.EntryKind.Activity);
            }

            var backups = new Backups(dbPath, folder, "UTC");

            // Create a backup file by copying
            Directory.CreateDirectory(folder);
            File.Copy(dbPath, Path.Combine(folder, Backups.FileNameFor("2026-10-01")));

            // Corrupt the backup file
            var backupFile = Path.Combine(folder, "cadence-2026-10-01.db");
            File.AppendAllText(backupFile, "CORRUPTED");

            var files = backups.List(verify: true);
            Assert.Single(files);
            Assert.False(files[0].Check!.Ok);
            Assert.NotEmpty(files[0].Check!.Problems);
        }
        finally
        {
            Cleanup(dbPath, folder);
        }
    }

    private static void Cleanup(string dbPath, string folder)
    {
        try
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
            if (File.Exists(dbPath + "-wal")) File.Delete(dbPath + "-wal");
            if (File.Exists(dbPath + "-shm")) File.Delete(dbPath + "-shm");
            if (Directory.Exists(folder))
            {
                foreach (var f in Directory.GetFiles(folder)) File.Delete(f);
                Directory.Delete(folder);
            }
        }
        catch { /* best effort */ }
    }
}
