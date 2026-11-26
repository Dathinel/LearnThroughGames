using UnityEngine;

namespace GameLearning.HollowKnight;

/// <summary>
/// The companion's shield (effect "hollow-knight:shield"): a few seconds where enemies cannot hurt
/// the Knight. Counts game time, so it does not run out while a question card pauses the game.
/// Only clears the invulnerability it set itself, never the game's own (hit frames, cutscenes).
/// </summary>
internal sealed class Shield : MonoBehaviour
{
    public static Shield? Instance { get; private set; }

    /// <summary>The longest shield, whatever the hub asks (knowledge bonus can grow the amount).</summary>
    public const int MaxSeconds = 10;

    private float _until = -1f;
    private bool _active;

    private void Awake() => Instance = this;

    public void Grant(int seconds)
    {
        var hero = HeroController.instance;
        if (hero == null) return;
        var start = Mathf.Max(Time.time, _until);
        _until = start + Mathf.Clamp(seconds, 1, MaxSeconds);
        if (!_active && hero.cState.invulnerable) return; // the game already protects the Knight
        _active = true;
        hero.cState.invulnerable = true;
        Flash(hero);
    }

    private void Update()
    {
        if (!_active) return;
        var hero = HeroController.instance;
        if (hero == null) { _active = false; return; }
        // Keep it on (taking damage elsewhere may reset the flag), and blink near the end.
        hero.cState.invulnerable = true;
        if (Time.time < _until) return;
        _active = false;
        hero.cState.invulnerable = false;
        Flash(hero);
    }

    private void OnDestroy()
    {
        if (_active && HeroController.instance != null) HeroController.instance.cState.invulnerable = false;
    }

    private static void Flash(HeroController hero)
    {
        try { hero.GetComponent<SpriteFlash>()?.flashFocusHeal(); } catch { /* cosmetic only */ }
    }
}
