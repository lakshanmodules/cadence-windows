using System;
using System.Text.Json;

namespace Cadence.Core;

/// <summary>
/// Canonical JSON representation for hashing and proof export.
/// Uses RFC 8785 / JCS canonical form: sorted keys, no whitespace, minimal numbers.
/// </summary>
public static class CanonicalJson
{
    public static string Serialize(object? value) =>
        CanonicalJsonWriter.Serialize(value);

    public static byte[] SerializeBytes(object? value) =>
        CanonicalJsonWriter.SerializeBytes(value);

    public static T? Deserialize<T>(string json) =>
        System.Text.Json.JsonSerializer.Deserialize<T>(json);
}
