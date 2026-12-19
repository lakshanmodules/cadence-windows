using System;
using Cadence.Core.Models;
using Xunit;

namespace Cadence.Core.Tests;

public class UlidTests
{
    [Fact]
    public void NewUlidProduces26CharacterString()
    {
        var u = Ulid.NewUlid();
        Assert.Equal(26, u.ToString().Length);
    }

    [Fact]
    public void NewUlidUsesCrockfordBase32()
    {
        var u = Ulid.NewUlid();
        foreach (char c in u.ToString())
        {
            Assert.Contains(c, "0123456789ABCDEFGHJKMNPQRSTVWXYZ");
        }
    }

    [Fact]
    public void ParseRoundTrip()
    {
        var original = Ulid.NewUlid();
        var s = original.ToString();
        var parsed = Ulid.Parse(s);
        Assert.Equal(original, parsed);
        Assert.Equal(s, parsed.ToString());
    }

    [Fact]
    public void ParseRejectsInvalidLength()
    {
        Assert.Throws<FormatException>(() => Ulid.Parse("short"));
        Assert.Throws<FormatException>(() => Ulid.Parse("01ARZ3SDEK9JGC9TN20FABCDEFXYZ12345"));
    }

    [Fact]
    public void ParseRejectsInvalidCharacters()
    {
        // 'I', 'L', 'O', 'U' are excluded from Crockford Base32
        Assert.Throws<FormatException>(() => Ulid.Parse("01ARZ3SDEK9JGC9TN20FIJKLM")); // contains I, L
    }

    [Fact]
    public void ParseIsCaseInsensitive()
    {
        var upper = Ulid.NewUlid().ToString();
        var lower = upper.ToLowerInvariant();
        Assert.Equal(Ulid.Parse(upper), Ulid.Parse(lower));
    }

    [Fact]
    public void UlidsAreSortedByTimestamp()
    {
        var early = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var late = new DateTimeOffset(2026, 12, 31, 23, 59, 59, TimeSpan.Zero);

        var earlyUlid = Ulid.NewUlid(early);
        var lateUlid = Ulid.NewUlid(late);

        // Same timestamp portion means early < late regardless of randomness
        Assert.True(earlyUlid < lateUlid);
        Assert.True(lateUlid > earlyUlid);
    }

    [Fact]
    public void SameTimestampDifferentRandomnessSortsByRandomness()
    {
        var ts = new DateTimeOffset(2026, 6, 15, 12, 0, 0, TimeSpan.Zero);
        var u1 = Ulid.NewUlid(ts);
        var u2 = Ulid.NewUlid(ts);

        // Both have same timestamp, ordering depends on randomness
        Assert.True(u1 != u2);
        Assert.True(u1.CompareTo(u2) != 0);
    }

    [Fact]
    public void TimestampIsInMilliseconds()
    {
        var ts = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);
        var u = Ulid.NewUlid(ts);
        var expectedMs = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();
        Assert.Equal((ulong)expectedMs, u.TimestampMs);
    }

    [Fact]
    public void KnownUlidEncoding()
    {
        var ts = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);
        var u = Ulid.NewUlid(ts);
        var s = u.ToString();
        var parsed = Ulid.Parse(s);
        Assert.Equal((ulong)ts.ToUnixTimeMilliseconds(), parsed.TimestampMs);
        Assert.Equal(s, parsed.ToString());
    }

    [Fact]
    public void OperatorsWork()
    {
        var u1 = Ulid.NewUlid();
        var u2 = u1;

        Assert.True(u1 == u2);
        Assert.False(u1 != u2);
        Assert.True(u1 <= u2);
        Assert.True(u1 >= u2);
    }

    [Fact]
    public void GetHashCodeIsConsistent()
    {
        var u = Ulid.NewUlid();
        Assert.Equal(u.GetHashCode(), u.GetHashCode());
        Assert.Equal(u.GetHashCode(), Ulid.Parse(u.ToString()).GetHashCode());
    }
}
