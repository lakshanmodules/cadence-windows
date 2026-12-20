using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Cadence.Core.Hashing;
using Microsoft.Data.Sqlite;

namespace Cadence.Core.Store;

/// <summary>
/// SQLite store for the Cadence ledger. One connection per store, WAL mode,
/// hash-chained, schema v1 applied under BEGIN IMMEDIATE. Matches macOS schema.
/// </summary>
public sealed class SQLiteStore : IDisposable
{
    private readonly SqliteConnection _connection;
    private bool _disposed;

    public SQLiteStore(string dbPath)
    {
        // Create the database directory if it doesn't exist
        var dir = System.IO.Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
            System.IO.Directory.CreateDirectory(dir);

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
        }.ToString();

        _connection = new SqliteConnection(connectionString);
        _connection.Open();

        using (var cmd = _connection.CreateCommand())
        {
            cmd.CommandText =
                "PRAGMA journal_mode=WAL;" +
                "PRAGMA foreign_keys=ON;" +
                "PRAGMA busy_timeout=3000;";
            cmd.ExecuteNonQuery();
        }

        // Read user_version; refuse a newer store so we never overwrite a newer schema.
        int userVersion;
        using (var cmd = _connection.CreateCommand())
        {
            cmd.CommandText = "PRAGMA user_version;";
            userVersion = Convert.ToInt32(cmd.ExecuteScalar());
        }

        if (userVersion > Schema.CurrentVersion)
            throw new InvalidOperationException(
                $"Store at '{dbPath}' is schema v{userVersion}, which is newer than this build (v{Schema.CurrentVersion}). " +
                "Upgrade the app to open it.");

        if (userVersion == 0)
        {
            // Fresh store: apply schema v1, then mark user_version=1.
            using (var cmd = _connection.CreateCommand())
            {
                cmd.CommandText = "BEGIN IMMEDIATE;";
                cmd.ExecuteNonQuery();
            }
            try
            {
                foreach (var sql in Schema.MigrationSql)
                {
                    using var cmd = _connection.CreateCommand();
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }

                using var setVersion = _connection.CreateCommand();
                setVersion.CommandText = "PRAGMA user_version = 1;";
                setVersion.ExecuteNonQuery();

                using var commit = _connection.CreateCommand();
                commit.CommandText = "COMMIT;";
                commit.ExecuteNonQuery();
            }
            catch
            {
                using var rollback = _connection.CreateCommand();
                rollback.CommandText = "ROLLBACK;";
                rollback.ExecuteNonQuery();
                throw;
            }
        }
    }

    public string AppendEvent(string day, DateTimeOffset occurredAt, Actor actor, string type,
        string payloadJson, EntryKind kind = EntryKind.Activity, EntryOrigin origin = EntryOrigin.Self)
    {
        var prevHash = GetHeadHash() ?? "0000000000000000";
        var @event = new Event
        {
            Id = Guid.NewGuid().ToString("N"), // ULID string placeholder; replaced by real ULID in phase 2
            V = 1,
            At = occurredAt.ToString("o"),
            Actor = actor,
            Type = type,
            Subject = null,
            Day = day,
            Kind = kind,
            Origin = origin,
            Data = payloadJson,
            DataDigest = Sha256Hasher.Sha256Hex(payloadJson),
            Prev = prevHash,
            Hash = Sha256Hasher.HashEvent(prevHash, day, occurredAt, origin, kind, payloadJson),
        };

        using (var cmd = _connection.CreateCommand())
        {
            cmd.CommandText = @"
INSERT INTO events (id, v, at, actor, type, subject, day, kind, origin, data, data_digest, prev, hash)
VALUES (@id, @v, @at, @actor, @type, @subject, @day, @kind, @origin, @data, @dataDigest, @prev, @hash);";
            cmd.Parameters.AddWithValue("@id", @event.Id);
            cmd.Parameters.AddWithValue("@v", @event.V);
            cmd.Parameters.AddWithValue("@at", @event.At);
            cmd.Parameters.AddWithValue("@actor", @event.Actor.Id);
            cmd.Parameters.AddWithValue("@type", @event.Type);
            cmd.Parameters.AddWithValue("@subject", (object)@event.Subject ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@day", @event.Day);
            cmd.Parameters.AddWithValue("@kind", @event.Kind.ToString());
            cmd.Parameters.AddWithValue("@origin", @event.Origin.ToString());
            cmd.Parameters.AddWithValue("@data", @event.Data);
            cmd.Parameters.AddWithValue("@dataDigest", @event.DataDigest);
            cmd.Parameters.AddWithValue("@prev", @event.Prev);
            cmd.Parameters.AddWithValue("@hash", @event.Hash);
            cmd.ExecuteNonQuery();
        }

        return @event.Hash;
    }

    private static string Sha256Hex(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        using var sha = SHA256.Create();
        var hashBytes = sha.ComputeHash(bytes);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }

    /// <summary>
    /// First 8 bytes of a hex hash as ulong — used by callers that still need a numeric id.
    /// </summary>
    private static ulong HashToUlong(string hexHash)
    {
        var bytes = new byte[8];
        for (int i = 0; i < 8; i++)
            bytes[i] = Convert.ToByte(hexHash.Substring(i * 2, 2), 16);
        return BitConverter.ToUInt64(bytes, 0);
    }

    public List<Event> ReadLedger(string? day = null)
    {
        var events = new List<Event>();
        using var cmd = _connection.CreateCommand();
        if (day is not null)
        {
            cmd.CommandText = "SELECT seq, id, v, at, actor, type, subject, day, kind, origin, data, data_digest, prev, hash FROM events WHERE day = @day ORDER BY seq";
            cmd.Parameters.AddWithValue("@day", day);
        }
        else
        {
            cmd.CommandText = "SELECT seq, id, v, at, actor, type, subject, day, kind, origin, data, data_digest, prev, hash FROM events ORDER BY seq";
        }

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            events.Add(new Event
            {
                Seq = reader.GetInt64(0),
                Id = reader.GetString(1),
                V = reader.GetInt32(2),
                At = reader.GetString(3),
                Actor = new Actor { Id = reader.GetString(4) },
                Type = reader.GetString(5),
                Subject = reader.IsDBNull(6) ? null : reader.GetString(6),
                Day = reader.GetString(7),
                Kind = Enum.Parse<EntryKind>(reader.GetString(8)),
                Origin = Enum.Parse<EntryOrigin>(reader.GetString(9)),
                Data = reader.GetString(10),
                DataDigest = reader.GetString(11),
                Prev = reader.GetString(12),
                Hash = reader.GetString(13),
            });
        }
        return events;
    }

    public string? GetHeadHash()
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = "SELECT hash FROM events ORDER BY seq DESC LIMIT 1";
        var result = cmd.ExecuteScalar();
        return result == null || result == DBNull.Value ? null : result.ToString();
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _connection.Dispose();
            _disposed = true;
        }
    }

    /// <summary>
    /// VACUUM INTO for creating backup snapshots.
    /// Matches macOS Cadence Backup backups using VACUUM INTO.
    /// </summary>
    public void VacuumInto(string targetPath)
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = $"VACUUM INTO '{targetPath.Replace("'", "''")}'";
        cmd.ExecuteNonQuery();
    }

    public long EventCount()
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM events";
        var result = cmd.ExecuteScalar();
        return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
    }

    public bool IsSealed(string day)
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = @"
            SELECT type FROM events 
            WHERE day = @day AND type IN ('day.seal', 'day.reopen')
            ORDER BY seq DESC LIMIT 1";
        cmd.Parameters.AddWithValue("@day", day);
        var result = cmd.ExecuteScalar();
        return result != null && result.ToString() == "day.seal";
    }

    public int GetUserVersion()
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = "PRAGMA user_version;";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public string DumpSchema()
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = "SELECT sql FROM sqlite_master WHERE sql IS NOT NULL ORDER BY name;";
        using var reader = cmd.ExecuteReader();
        var parts = new List<string>();
        while (reader.Read())
        {
            parts.Add(reader.GetString(0));
        }
        return string.Join(";\n", parts) + ";";
    }
}
