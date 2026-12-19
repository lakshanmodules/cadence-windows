using System;
using System.Security.Cryptography;

namespace Cadence.Core.Models;

/// <summary>
/// ULID — Universally Unique Lexicographically Sortable Identifier.
///
/// 128-bit identifier: 48-bit timestamp (milliseconds since Unix epoch)
/// + 80-bit randomness. Canonically encoded as a 26-character
/// Crockford Base32 string. Lexicographically sortable by timestamp.
///
/// Specification: https://github.com/ulid/spec
/// </summary>
public readonly struct Ulid : IComparable<Ulid>, IEquatable<Ulid>
{
    private static readonly char[] CrockfordBase32 =
        "0123456789ABCDEFGHJKMNPQRSTVWXYZ".ToCharArray();

    private static readonly int[] DecodeTable = BuildDecodeTable();

    private static int[] BuildDecodeTable()
    {
        var table = new int[128];
        for (int i = 0; i < table.Length; i++) table[i] = -1;
        for (int i = 0; i < CrockfordBase32.Length; i++)
        {
            char c = CrockfordBase32[i];
            table[c] = i;
            if (char.IsLetter(c))
                table[char.ToLowerInvariant(c)] = i;
        }
        return table;
    }

    private readonly byte[] _bytes; // 16 bytes: timestampMs (6 bytes, big-endian) + randomness (10 bytes, big-endian)

    private Ulid(byte[] bytes)
    {
        _bytes = bytes;
    }

    /// <summary>Milliseconds since Unix epoch (48 bits).</summary>
    public ulong TimestampMs
    {
        get
        {
            ulong ts = 0;
            for (int i = 0; i < 6; i++)
                ts = (ts << 8) | _bytes[i];
            return ts;
        }
    }

    /// <summary>Randomness component (80 bits).</summary>
    public ulong Randomness
    {
        get
        {
            ulong r = 0;
            for (int i = 6; i < 16; i++)
                r = (r << 8) | _bytes[i];
            return r;
        }
    }

    /// <summary>Create a new ULID from the current time and random bytes.</summary>
    public static Ulid NewUlid()
    {
        return NewUlid(DateTimeOffset.UtcNow);
    }

    /// <summary>Create a new ULID from a specific time and random bytes.</summary>
    public static Ulid NewUlid(DateTimeOffset timestamp)
    {
        ulong ts = (ulong)timestamp.ToUnixTimeMilliseconds();
        byte[] bytes = new byte[16];

        // Timestamp: 48 bits, big-endian, in bytes 0-5
        for (int i = 5; i >= 0; i--)
        {
            bytes[i] = (byte)(ts & 0xFF);
            ts >>= 8;
        }

        // Randomness: 80 bits, big-endian, in bytes 6-15
        byte[] random = new byte[10];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(random);
        Array.Copy(random, 0, bytes, 6, 10);

        return new Ulid(bytes);
    }

    /// <summary>Parse a 26-character Crockford Base32 ULID string.</summary>
    public static Ulid Parse(string s)
    {
        if (string.IsNullOrEmpty(s))
            throw new ArgumentNullException(nameof(s));
        if (s.Length != 26)
            throw new FormatException($"ULID must be 26 characters, got {s.Length}");

        // Decode 26 chars × 5 bits = 130 bits into 16 bytes (128 bits)
        // Top 2 bits are always 0
        byte[] bytes = new byte[16];
        int bitPos = 127; // Start from MSB of the 128-bit value

        for (int i = 0; i < 26; i++)
        {
            int digit = DecodeTable[s[i]];
            if (digit < 0)
                throw new FormatException($"Invalid ULID character '{s[i]}' at position {i}");

            // Write 5 bits starting at bitPos
            for (int j = 0; j < 5; j++)
            {
                int bit = bitPos - j;
                int byteIndex = bit / 8;
                int bitIndex = 7 - (bit % 8);
                if ((digit & (1 << (4 - j))) != 0)
                    bytes[byteIndex] |= (byte)(1 << bitIndex);
                else
                    bytes[byteIndex] &= (byte)(~(1 << bitIndex));
            }
            bitPos -= 5;
        }

        return new Ulid(bytes);
    }

    /// <summary>Encode as 26-character Crockford Base32 string.</summary>
    public override string ToString()
    {
        var chars = new char[26];

        // Extract 5-bit groups from the 128-bit value, MSB first
        for (int i = 0; i < 26; i++)
        {
            int startBit = 127 - i * 5;
            uint value = 0;
            for (int j = 0; j < 5; j++)
            {
                int bit = startBit - j;
                int byteIndex = bit / 8;
                int bitIndex = 7 - (bit % 8);
                value = (value << 1) | (uint)((_bytes[byteIndex] >> bitIndex) & 1);
            }
            chars[i] = CrockfordBase32[value];
        }

        return new string(chars);
    }

    public int CompareTo(Ulid other)
    {
        for (int i = 0; i < 16; i++)
        {
            int c = _bytes[i].CompareTo(other._bytes[i]);
            if (c != 0) return c;
        }
        return 0;
    }

    public bool Equals(Ulid other)
    {
        for (int i = 0; i < 16; i++)
        {
            if (_bytes[i] != other._bytes[i]) return false;
        }
        return true;
    }

    public override bool Equals(object? obj) => obj is Ulid other && Equals(other);
    public override int GetHashCode()
    {
        int h = 0;
        for (int i = 0; i < 16; i++)
            h = h * 31 + _bytes[i];
        return h;
    }

    public static bool operator ==(Ulid left, Ulid right) => left.Equals(right);
    public static bool operator !=(Ulid left, Ulid right) => !left.Equals(right);
    public static bool operator <(Ulid left, Ulid right) => left.CompareTo(right) < 0;
    public static bool operator >(Ulid left, Ulid right) => left.CompareTo(right) > 0;
    public static bool operator <=(Ulid left, Ulid right) => left.CompareTo(right) <= 0;
    public static bool operator >=(Ulid left, Ulid right) => left.CompareTo(right) >= 0;
}
