using System;

/// <summary>
/// Describes a single fade transition. Build one of these per call site and
/// pass it to TransitionManager.Instance.DoTransition(...).
///
/// All fields are optional except where noted - leave things null/default
/// to skip that step entirely.
/// </summary>
public class TransitionRequest
{
    /// <summary>
    /// Scene to load via SceneManager, by build name (e.g. "HeistScene").
    /// Leave null to stay in the current scene (e.g. door transitions).
    /// </summary>
    public string sceneName;

    /// <summary>
    /// Runs while the screen is fully black, after the scene load (if any)
    /// completes, before fade-in starts. Use this for teleporting the
    /// player, moving the camera, etc. - anything that should never be
    /// visible to the player.
    /// </summary>
    public Action onBlackScreen;

    /// <summary>
    /// A single line of dialogue to type out while the screen is black.
    /// Leave null for no dialogue. Per the project's current scope,
    /// transitions only ever show one line, advanced by the player's
    /// interact input (same action used for normal interactions).
    /// Runs AFTER onBlackScreen, so it can reference state onBlackScreen set up.
    /// </summary>
    public string dialogueLine;

    /// <summary>
    /// Invoked once the transition fully completes (fade back in finished).
    /// Optional - use for cleanup, re-enabling something, analytics, etc.
    /// </summary>
    public Action onComplete;
}