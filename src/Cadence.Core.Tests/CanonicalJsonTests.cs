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
        Assert.DoesNotContain(" ", result);
        Assert.DoesNotContain("\n", result);
        Assert.DoesNotContain("\t", result);
        Assert.DoesNotContain("\r", result);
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
        Assert.True(((JsonElement)back!["mid"]!).GetBoolean());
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

    [Fact]
    public void SerializesNestedArraysAndMixedTypes()
    {
        var obj = new Dictionary<string, object?>
        {
            ["mixed"] = new List<object?> { 1, "two", true, null, new Dictionary<string, object?> { ["nested"] = 3.5 } },
            ["empty_array"] = new List<object?>(),
            ["empty_object"] = new Dictionary<string, object?>(),
        };
        var result = CanonicalJson.Serialize(obj);
        Assert.Equal("{\"empty_array\":[],\"empty_object\":{},\"mixed\":[1,\"two\",true,null,{\"nested\":3.5}]}", result);
    }

    [Fact]
    public void SerializesFloatingPointMinimally()
    {
        var obj = new Dictionary<string, object?>
        {
            ["pi"] = 3.14,
            ["zero"] = 0.0,
            ["neg"] = -2.5,
        };
        var result = CanonicalJson.Serialize(obj);
        Assert.Equal("{\"neg\":-2.5,\"pi\":3.14,\"zero\":0}", result);
    }

    [Fact]
    public void SerializesLongAndUlongValues()
    {
        var obj = new Dictionary<string, object?>
        {
            ["long_val"] = 123456789012345L,
            ["ulong_val"] = 18446744073709551615UL,
        };
        var result = CanonicalJson.Serialize(obj);
        Assert.Equal("{\"long_val\":123456789012345,\"ulong_val\":18446744073709551615}", result);
    }
}
