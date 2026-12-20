using System.Text.Json.Serialization;

namespace Cadence.Core;

/// <summary>
/// Origin of an entry — never changes once set. Matches SPEC.md section 2.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EntryOrigin : byte
{
    Observed = 0,   // the Mac/Windows saw it
    Collected = 1,  // a source system has it, with a link
    Agent = 2,      // written by an agent you connected
    Self = 3,       // you typed it
}

/// <summary>
/// Kind of entry — what kind of work event this is.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EntryKind : byte
{
    Activity = 0,
    PlanTask = 1,
    PullRequest = 2,
    Review = 3,
    Meeting = 4,
    Initiative = 5,
    Incident = 6,
    GenAI = 7,
    Leave = 8,
    DaySealed = 9,
    TaskSlipped = 10,
    TaskDropped = 11,
}

/// <summary>
/// Status of a plan task within a sealed day.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SlipReason : byte
{
    None = 0,
    Blocked = 1,
    Deprioritized = 2,
    Overflow = 3,
    WrongEstimate = 4,
}
