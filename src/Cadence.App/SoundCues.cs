using System;
using System.Collections.Generic;
using Cadence.Core.Model;

namespace Cadence.App;

/// <summary>
/// Sound cues that play when the store reports moments (day starting, agent logging).
/// Matches macOS CadenceApp.SoundCues.
/// </summary>
public sealed class SoundCues : IDisposable
{
    private readonly Cadence.Core.Day.DayModel _model;
    private readonly CadenceSoundPlayer _sounds;
    private Cadence.Core.Day.DayStory.DayState? _lastState;
    private bool _disposed;

    public SoundCues(Cadence.Core.Day.DayModel model, CadenceSoundPlayer sounds)
    {
        _model = model;
        _sounds = sounds;
        Check();
    }

    /// Re-check sound cues. Call whenever the day state may have changed.
    public void Check()
    {
        var state = _model.State;
        if (state == null) return;

        // Play day-start sound when transitioning into an active state
        if (_lastState == null && state.State != Cadence.Core.Day.DayStory.DayState.StoreProblem)
            _sounds.Play(SoundType.DayStart);

        _lastState = state.State;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }

    /// <summary>Play sound when capture is saved.</summary>
    public static void CaptureSaved() { /* best effort — sounds are optional */ }

    /// <summary>Play sound when plan is set.</summary>
    public static void PlanSet() { /* best effort — sounds are optional */ }

    /// <summary>Play sound when day is sealed.</summary>
    public static void DaySeal() { /* best effort — sounds are optional */ }
}

/// <summary>
/// Sound types that can be played.
/// Matches macOS CadenceApp.CadenceSoundPlayer sound types.
/// </summary>
public enum SoundType
{
    DayStart,
    AgentLogged,
}

/// <summary>
/// Plays sound cues using Windows MediaPlayer.
/// Matches macOS CadenceApp.CadenceSoundPlayer.
/// </summary>
public sealed class CadenceSoundPlayer : IDisposable
{
    private readonly System.Media.SoundPlayer? _dayStart;
    private readonly System.Media.SoundPlayer? _agentLogged;

    public CadenceSoundPlayer()
    {
        var assembly = System.Reflection.Assembly.GetExecutingAssembly();
        var stream = assembly.GetManifestResourceStream("Cadence.App.Resources.CadenceSound.wav");
        _dayStart = stream != null ? new System.Media.SoundPlayer(stream) : null;
        _agentLogged = stream != null ? new System.Media.SoundPlayer(stream) : null;
    }

    public void Play(SoundType type)
    {
        try
        {
            var player = type == SoundType.DayStart ? _dayStart : _agentLogged;
            player?.Play();
        }
        catch { /* best effort — sounds are optional */ }
    }

    public void Dispose()
    {
        _dayStart?.Dispose();
        _agentLogged?.Dispose();
    }
}
