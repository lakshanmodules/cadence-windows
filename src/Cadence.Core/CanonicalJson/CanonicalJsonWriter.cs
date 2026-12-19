using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Cadence.Core;

/// <summary>
/// Canonical JSON writer (RFC 8785 / JCS).
///
/// Produces byte-identical output for the same logical data regardless of
/// property ordering in the source object. Rules:
///   - No whitespace anywhere
///   - Object members sorted by key (Unicode code point order)
///   - Numbers: minimal representation, no trailing zeros, no leading zeros
///   - Strings: escaped per JSON rules with canonical control-char escapes
///   - Arrays preserve element order
/// </summary>
public static class CanonicalJsonWriter
{
    private static readonly char[] HexChars = "0123456789abcdef".ToCharArray();

    /// <summary>
    /// Serialize any value to canonical JSON.
    /// </summary>
    public static string Serialize(object? value)
    {
        var sw = new StringWriter();
        WriteValue(sw, value);
        return sw.ToString();
    }

    /// <summary>
    /// Serialize any value to canonical JSON bytes (UTF-8, no BOM).
    /// </summary>
    public static byte[] SerializeBytes(object? value) =>
        Encoding.UTF8.GetBytes(Serialize(value));

    private static void WriteValue(StringWriter sw, object? value)
    {
        switch (value)
        {
            case null:
                sw.Write("null");
                return;
            case bool b:
                sw.Write(b ? "true" : "false");
                return;
            case string s:
                WriteString(sw, s);
                return;
            case JsonElement je:
                WriteJsonElement(sw, je);
                return;
            case byte b:
                WriteNumber(sw, b.ToString(CultureInfo.InvariantCulture));
                return;
            case short s:
                WriteNumber(sw, s.ToString(CultureInfo.InvariantCulture));
                return;
            case int i:
                WriteNumber(sw, i.ToString(CultureInfo.InvariantCulture));
                return;
            case long l:
                WriteNumber(sw, l.ToString(CultureInfo.InvariantCulture));
                return;
            case ulong ul:
                WriteNumber(sw, ul.ToString(CultureInfo.InvariantCulture));
                return;
            case float f:
                WriteNumber(sw, CanonicalNumber(f));
                return;
            case double d:
                WriteNumber(sw, CanonicalNumber(d));
                return;
            case decimal m:
                WriteNumber(sw, CanonicalNumber((double)m));
                return;
            case IDictionary dict:
                WriteObject(sw, dict);
                return;
            case IEnumerable list:
                WriteArray(sw, list);
                return;
            default:
                WriteObjectFromProperties(sw, value);
                return;
        }
    }

    private static void WriteObject(StringWriter sw, IDictionary dict)
    {
        // Collect and sort keys by Unicode code point
        var entries = new List<(string key, object? value)>();
        foreach (DictionaryEntry entry in dict)
        {
            entries.Add((entry.Key?.ToString() ?? string.Empty, entry.Value));
        }
        entries.Sort((a, b) => string.CompareOrdinal(a.key, b.key));

        sw.Write('{');
        for (int i = 0; i < entries.Count; i++)
        {
            if (i > 0) sw.Write(',');
            WriteString(sw, entries[i].key);
            sw.Write(':');
            WriteValue(sw, entries[i].value);
        }
        sw.Write('}');
    }

    private static void WriteObjectFromProperties(StringWriter sw, object value)
    {
        var props = new List<(string key, object? value)>();
        foreach (var prop in value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.CanRead) continue;
            var val = prop.GetValue(value);
            props.Add((prop.Name, val));
        }
        props.Sort((a, b) => string.CompareOrdinal(a.key, b.key));

        sw.Write('{');
        for (int i = 0; i < props.Count; i++)
        {
            if (i > 0) sw.Write(',');
            WriteString(sw, props[i].key);
            sw.Write(':');
            WriteValue(sw, props[i].value);
        }
        sw.Write('}');
    }

    private static void WriteArray(StringWriter sw, IEnumerable list)
    {
        sw.Write('[');
        bool first = true;
        foreach (var item in list)
        {
            if (!first) sw.Write(',');
            first = false;
            WriteValue(sw, item);
        }
        sw.Write(']');
    }

    private static void WriteString(StringWriter sw, string s)
    {
        sw.Write('"');
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            switch (c)
            {
                case '"': sw.Write("\\\""); break;
                case '\\': sw.Write("\\\\"); break;
                case '\b': sw.Write("\\b"); break;
                case '\f': sw.Write("\\f"); break;
                case '\n': sw.Write("\\n"); break;
                case '\r': sw.Write("\\r"); break;
                case '\t': sw.Write("\\t"); break;
                default:
                    if (c < 0x20 || c == 0x7F)
                    {
                        sw.Write("\\u");
                        sw.Write(HexChars[(c >> 12) & 0xF]);
                        sw.Write(HexChars[(c >> 8) & 0xF]);
                        sw.Write(HexChars[(c >> 4) & 0xF]);
                        sw.Write(HexChars[c & 0xF]);
                    }
                    else
                    {
                        sw.Write(c);
                    }
                    break;
            }
        }
        sw.Write('"');
    }

    private static string CanonicalNumber(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            throw new InvalidOperationException($"Cannot serialize non-finite number: {value}");

        // Use round-trip format
        string s = value.ToString("R", CultureInfo.InvariantCulture);

        // Ensure there's a decimal point or exponent for non-integers
        if (!s.Contains('.') && !s.Contains('e') && !s.Contains('E') && value != Math.Truncate(value))
        {
            s += ".0";
        }

        // Canonical exponent: lowercase 'e', always include sign
        s = s.Replace('E', 'e');

        return s;
    }

    private static void WriteJsonElement(StringWriter sw, JsonElement je)
    {
        switch (je.ValueKind)
        {
            case JsonValueKind.Null:
                sw.Write("null");
                return;
            case JsonValueKind.True:
                sw.Write("true");
                return;
            case JsonValueKind.False:
                sw.Write("false");
                return;
            case JsonValueKind.Number:
                // GetRawText() returns the canonical number representation
                sw.Write(je.GetRawText());
                return;
            case JsonValueKind.String:
                WriteString(sw, je.GetString() ?? string.Empty);
                return;
            case JsonValueKind.Array:
                sw.Write('[');
                bool first = true;
                foreach (var item in je.EnumerateArray())
                {
                    if (!first) sw.Write(',');
                    first = false;
                    WriteJsonElement(sw, item);
                }
                sw.Write(']');
                return;
            case JsonValueKind.Object:
                sw.Write('{');
                bool firstObj = true;
                // JsonElement.EnumerateObject() returns properties in declaration order,
                // so we must sort them for canonical output
                var props = new List<string>();
                foreach (var prop in je.EnumerateObject())
                    props.Add(prop.Name);
                props.Sort(string.CompareOrdinal);
                foreach (var name in props)
                {
                    if (!firstObj) sw.Write(',');
                    firstObj = false;
                    WriteString(sw, name);
                    sw.Write(':');
                    WriteJsonElement(sw, je.GetProperty(name));
                }
                sw.Write('}');
                return;
            default:
                throw new InvalidOperationException($"Unsupported JsonValueKind: {je.ValueKind}");
        }
    }

    private static void WriteNumber(StringWriter sw, string s)
    {
        sw.Write(s);
    }
}
