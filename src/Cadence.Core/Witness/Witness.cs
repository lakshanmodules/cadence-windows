using System;
using System.Text;

namespace Cadence.Core.Witness;

/// <summary>
/// Witness codes: 16-character codes from the ledger head for stand-up verification.
/// Matches macOS Cadence Witness.Witness.
/// Uses Crockford base32 alphabet: 0-9 and A-Z without I, L, O, U (no ambiguous chars).
/// The code is derived from the checkpoint event's hash (hex string), not the head hash.
/// </summary>
public static class Witness
{
    /// <summary>
    /// Crockford base32 alphabet: 32 characters, no ambiguous glyphs.
    /// </summary>
    private static readonly char[] Alphabet =
        "0123456789ABCDEFGHJKMNPQRSTVWXYZ".ToCharArray();

    /// <summary>
    /// Generate a 16-character witness code from a hex hash string.
    /// Uses 16 distinct byte positions so the code never repeats in a pattern.
    /// </summary>
    public static string Generate(string headHashHex)
    {
        if (string.IsNullOrEmpty(headHashHex))
            return new string('0', 16);

        // Convert hex string to bytes
        var bytes = new byte[headHashHex.Length / 2];
        for (int i = 0; i < bytes.Length; i++)
        {
            bytes[i] = Convert.ToByte(headHashHex.Substring(i * 2, 2), 16);
        }

        var sb = new StringBuilder(16);
        for (int i = 0; i < 16; i++)
        {
            var index = bytes[i % bytes.Length] % Alphabet.Length;
            sb.Append(Alphabet[index]);
        }
        return sb.ToString();
    }

    /// <summary>
    /// Generate a 16-character witness code from a ulong hash (backward compat).
    /// </summary>
    public static string Generate(ulong headHash)
    {
        var bytes = BitConverter.GetBytes(headHash);
        var sb = new StringBuilder(16);
        for (int i = 0; i < 16; i++)
        {
            var index = bytes[i % bytes.Length] % Alphabet.Length;
            sb.Append(Alphabet[index]);
        }
        return sb.ToString();
    }

    /// <summary>
    /// Verify a witness code against a hex hash string.
    /// </summary>
    public static bool Verify(string code, string headHashHex)
    {
        if (string.IsNullOrEmpty(code) || code.Length != 16)
            return false;
        return Generate(headHashHex) == code;
    }

    /// <summary>
    /// Verify a witness code against a ulong hash (backward compat).
    /// </summary>
    public static bool Verify(string code, ulong headHash)
    {
        if (string.IsNullOrEmpty(code) || code.Length != 16)
            return false;
        return Generate(headHash) == code;
    }
}
