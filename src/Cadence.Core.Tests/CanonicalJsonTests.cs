using System;
using System.Collections.Generic;
using System.Text.Json;
using Cadence.Core;
using Xunit;

namespace Cadence.Core.Tests;

public class CanonicalJsonTests
{
    [Fact]
    public void SerializesObjectWithSortedKeys()
    {
        var obj = new Dictionary<string, object?>
        {
            ["zebra"] = 1,
            ["alpha"] = "two",
            ["mid"] = true,
        };
        var result = CanonicalJson.Serialize(obj);
        // Keys must be sorted: alpha, mid, zebra
        Assert.Equal("{\"alpha\":\"two\",\"mid\":true,\"zebra\":1}", result);
    }

    [Fact]
    public void SerializesNestedObjectsWithSortedKeys()
    {
        var inner = new Dictionary<string, object?>
        {
            ["b"] = 2,
            ["a"] = 1,
        };
        var outer = new Dictionary<string, object?>
        {
            ["d"] = 4,
            ["c"] = inner,
        };
        var result = CanonicalJson.Serialize(outer);
        Assert.Equal("{\"c\":{\"a\":1,\"b\":2},\"d\":4}", result);
    }

    [Fact]
    public void SerializesArraysInOrder()
    {
        var arr = new List<object?> { 3, 1, 2 };
        var result = CanonicalJson.Serialize(arr);
        Assert.Equal("[3,1,2]", result);
    }

    [Fact]
    public void SerializesNoWhitespace()
    {
        var obj = new Dictionary<string, object?>
        {
            ["a"] = 1,
            ["b"] = 2,
        };
        var result = CanonicalJson.Serialize(obj);
        Assert.False(result.Contains(" "));
        Assert.False(result.Contains("\n"));
        Assert.False(result.Contains("\t"));
        Assert.False(result.Contains("\r"));
    }

    [Fact]
    public void SerializesStringsWithEscapes()
    {
        var obj = new Dictionary<string, object?>
        {
            ["msg"] = "say \"hello\"\\n",
        };
        var result = CanonicalJson.Serialize(obj);
        Assert.Equal("{\"msg\":\"say \\\"hello\\\"\\\\n\"}", result);
    }

    [Fact]
    public void SerializesNumbersMinimally()
    {
        var obj = new Dictionary<string, object?>
        {
            ["int"] = 42,
            ["zero"] = 0,
            ["neg"] = -7,
        };
        var result = CanonicalJson.Serialize(obj);
        Assert.Equal("{\"int\":42,\"neg\":-7,\"zero\":0}", result);
    }

    [Fact]
    public void SerializesNullAndBooleans()
    {
        var obj = new Dictionary<string, object?>
        {
            ["n"] = null,
            ["t"] = true,
            ["f"] = false,
        };
        var result = CanonicalJson.Serialize(obj);
        Assert.Equal("{\"f\":false,\"n\":null,\"t\":true}", result);
    }

    [Fact]
    public void RoundTripDeserialize()
    {
        var obj = new Dictionary<string, object?>
        {
            ["alpha"] = "two",
            ["mid"] = true,
            ["zebra"] = 1,
        };
        var json = CanonicalJson.Serialize(obj);
        var back = CanonicalJson.Deserialize<Dictionary<string, object?>>(json);
        Assert.Equal("two", back!["alpha"]!.ToString());
        Assert.Equal(true, ((JsonElement)back!["mid"]!).GetBoolean());
        Assert.Equal(1, ((JsonElement)back!["zebra"]!).GetInt32());
    }

    [Fact]
    public void ProducesDeterministicOutputRegardlessOfInputOrder()
    {
        var dict1 = new Dictionary<string, object?>
        {
            ["b"] = 2,
            ["a"] = 1,
        };
        var dict2 = new Dictionary<string, object?>
        {
            ["a"] = 1,
            ["b"] = 2,
        };
        Assert.Equal(CanonicalJson.Serialize(dict1), CanonicalJson.Serialize(dict2));
    }

    [Fact]
    public void ByteIdenticalRebuild()
    {
        // Simulate: serialize, deserialize, serialize again — must be byte-identical
        var obj = new Dictionary<string, object?>
        {
            ["day"] = "2026-10-01",
            ["prev_hash"] = 0UL,
            ["occurred_at"] = "2026-10-01T09:00:00+00:00",
            ["origin"] = "self",
            ["kind"] = "activity",
            ["payload"] = new Dictionary<string, object?>
            {
                ["description"] = "Started workday",
                ["ticket"] = null,
            },
        };
        var first = CanonicalJson.Serialize(obj);
        var second = CanonicalJson.Serialize(CanonicalJson.Deserialize<Dictionary<string, object?>>(first));
        Assert.Equal(first, second);
    }
}
