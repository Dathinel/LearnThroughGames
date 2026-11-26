using System;
using Newtonsoft.Json.Linq;

namespace GameLearning.HollowKnight;

/// <summary>Maps standard protocol effects to Hollow Knight. Runs on Unity's main thread only.</summary>
internal static class Effects
{
    public const string CurrencyGrant = "currency.grant";
    public const string HealthRestore = "health.restore";
    /// <summary>The companion's power: refill soul (amount = soul, 33 = one spell).</summary>
    public const string SoulGrant = "hollow-knight:soul.grant";
    /// <summary>The companion's power: a few seconds of protection (amount = seconds).</summary>
    public const string ShieldGrant = "hollow-knight:shield";

    /// <returns>null when applied, otherwise the reason it was not.</returns>
    public static string? Apply(string name, JObject parameters)
    {
        var hero = HeroController.instance;
        if (hero == null) return "The Knight is not in the world right now.";
        var amount = parameters.Value<int?>("amount") ?? 0;
        if (amount <= 0) return "amount must be a positive number.";

        switch (name)
        {
            case CurrencyGrant:
                hero.AddGeo(Math.Min(amount, 1000));
                return null;
            case HealthRestore:
                hero.AddHealth(Math.Min(amount, 3));
                return null;
            case SoulGrant:
                hero.AddMPCharge(Math.Min(amount, 99));
                try { GameCameras.instance?.soulOrbFSM?.SendEvent("MP GAIN"); } catch { /* the HUD catches up later */ }
                return null;
            case ShieldGrant:
                if (Shield.Instance == null) return "The shield is not ready.";
                Shield.Instance.Grant(amount);
                return null;
            default:
                return $"Unknown effect '{name}'.";
        }
    }
}
