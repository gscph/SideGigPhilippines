namespace SideGigPh.Maui.Services;

/// <summary>The port that wakes the server (a cold API and a paused database). Best effort: never throws.</summary>
public interface IServerWarmup
{
    Task WarmUpAsync();

    /// <summary>When the server last answered any request from this app (null before the first): it was awake then.</summary>
    DateTimeOffset? LastAnswerAt { get; }
}
