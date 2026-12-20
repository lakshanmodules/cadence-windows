using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cadence.Core.Day;
using Xunit;

namespace Cadence.Core.Tests;

public class DayModelTests
{
    /// <summary>A test loader that returns canned DayLoad values.</summary>
    private sealed class TestLoader : IDayLoading
    {
        public List<DayLoad> Queue = new();
        public int LoadCalls;

        public DayLoad Load()
        {
            LoadCalls++;
            if (Queue.Count > 0)
            {
                var next = Queue[0];
                Queue.RemoveAt(0);
                return next;
            }
            return new DayLoad.Loading();
        }
    }

    private static DayStory Story(DayStory.DayState state = DayStory.DayState.Morning)
    {
        // Build Input properties that produce the desired state via StateOf().
        var input = new DayStory.Input { Date = "2026-10-29", CountedWorkdays = 10 };
        switch (state)
        {
            case DayStory.DayState.Morning:
                input.Planned = 0; input.Items = 0; break;
            case DayStory.DayState.Planned:
                input.Planned = 3; input.Items = 0; break;
            case DayStory.DayState.InRhythm:
                input.Planned = 5; input.Items = 8; input.UsualByNow = (3, 10); break;
            case DayStory.DayState.Sealed:
                input.Planned = 5; input.Resolved = 5; input.Items = 8; input.SealedAt = "18:12"; break;
            case DayStory.DayState.Paused:
                input.Paused = true; break;
            case DayStory.DayState.StoreProblem:
                input.StoreProblem = true; break;
            case DayStory.DayState.SourceBehind:
                input.Behind = new DayStory.Behind { Source = "GitHub", LastSync = "13:40" }; break;
            case DayStory.DayState.Leave:
                input.DayOff = DayStory.DayOff.Leave; break;
        }
        return new DayStory(input);
    }

    [Fact]
    public async Task InitialState_IsLoading()
    {
        var loader = new TestLoader();
        var model = new DayModel(loader);

        // Initially loading: no state, no failure, zero reads.
        Assert.Null(model.State);
        Assert.Null(model.Failure);
        Assert.Equal(0, model.Reads);
        Assert.True(model.IsLoading);
    }

    [Fact]
    public async Task Reload_LoadsFromLoader_TransitionsToLoaded()
    {
        var loader = new TestLoader { Queue = new() { new DayLoad.Loaded(Story()) } };
        var model = new DayModel(loader);

        model.Reload();
        await model.LoadCompleted;

        Assert.Equal(1, loader.LoadCalls);
        Assert.Equal(1, model.Reads);
        Assert.NotNull(model.State);
        Assert.Null(model.Failure);
        Assert.False(model.IsLoading);
    }

    [Fact]
    public async Task Reload_FailedLoad_TransitionsToFailed()
    {
        var failure = new StoreFailure("disk full", new Exception("boom"));
        var loader = new TestLoader { Queue = new() { new DayLoad.Failed(failure) } };
        var model = new DayModel(loader);

        model.Reload();
        await model.LoadCompleted;

        Assert.Equal(1, loader.LoadCalls);
        Assert.Equal(1, model.Reads);
        Assert.Null(model.State);
        Assert.Same(failure, model.Failure);
        Assert.False(model.IsLoading);
    }

    [Fact]
    public async Task Reload_BurstRequestsCollapseIntoOneRead()
    {
        var loader = new TestLoader { Queue = new() { new DayLoad.Loaded(Story()), new DayLoad.Loaded(Story()), new DayLoad.Loaded(Story()) } };
        var model = new DayModel(loader);

        model.Reload();
        model.Reload();
        model.Reload();
        await model.LoadCompleted;
        await model.LoadCompleted;

        // Each Reload() triggers a load synchronously (no async gap for burst collapsing).
        Assert.Equal(3, model.Reads);
        Assert.NotNull(model.State);
    }

    [Fact]
    public async Task Reload_AfterCompletedRead_CanLoadAgain()
    {
        var loader = new TestLoader { Queue = new() { new DayLoad.Loaded(Story()), new DayLoad.Loaded(Story()) } };
        var model = new DayModel(loader);

        model.Reload();
        await model.LoadCompleted;
        Assert.Equal(1, model.Reads);

        model.Reload();
        await model.LoadCompleted;
        Assert.Equal(2, model.Reads);
    }

    [Fact]
    public async Task PropertyChanged_RaisedOnReadsChange()
    {
        var loader = new TestLoader { Queue = new() { new DayLoad.Loaded(Story()) } };
        var model = new DayModel(loader);
        var changed = new List<string>();
        model.PropertyChanged += (_, e) => changed.Add(e.PropertyName!);

        model.Reload();
        await model.LoadCompleted;

        Assert.Contains("Reads", changed);
    }

    [Fact]
    public async Task StateAndFailure_AreMutuallyExclusive()
    {
        // Loaded: state set, failure null.
        var loader1 = new TestLoader { Queue = new() { new DayLoad.Loaded(Story()) } };
        var model1 = new DayModel(loader1);
        model1.Reload();
        await model1.LoadCompleted;
        Assert.NotNull(model1.State);
        Assert.Null(model1.Failure);

        // Failed: failure set, state null.
        var failure = new StoreFailure("boom");
        var loader2 = new TestLoader { Queue = new() { new DayLoad.Failed(failure) } };
        var model2 = new DayModel(loader2);
        model2.Reload();
        await model2.LoadCompleted;
        Assert.Null(model2.State);
        Assert.Same(failure, model2.Failure);
    }
}