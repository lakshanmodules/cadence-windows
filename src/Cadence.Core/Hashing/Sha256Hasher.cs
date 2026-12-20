using System.Security.Cryptography;
using System.Text;

namespace Cadence.Core.Hashing;

/// <summary>
/// SHA-256 event hashing for the hash-chained ledger.
/// Returns hex SHA-256 over the canonical event encoding.
/// </summary>
public static class Sha256Hasher
{
    public static string HashEvent(string prevHashHex, string day, DateTimeOffset occurredAt,
        EntryOrigin origin, EntryKind kind, string payloadJson)
    {
        var dataDigest = Sha256Hex(payloadJson);
        var input = $"{prevHashHex}|{day}|{occurredAt:o}|{origin}|{kind}|{payloadJson}|{dataDigest}";
        return Sha256Hex(input);
    }

    public static string Sha256Hex(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        using var sha = SHA256.Create();
        var hashBytes = sha.ComputeHash(bytes);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }
}
