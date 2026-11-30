using System.Runtime.InteropServices.Marshalling;
using Robust.Shared;
using Robust.Shared.Configuration;

namespace Content.Shared._Persistence14.CCVars;

[CVarDefs]
public sealed partial class PersistenceCVars : CVars
{
    /// <summary>
    ///     The probability that a normal player's prayer is heard by the admins
    /// </summary>
    public static readonly CVarDef<float> NormalPrayerMessageChance = CVarDef.Create("ps14.normal_prayer_chance", 0.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The probability that a normal player's prayer is heard by the admins");

    /// <summary>
    ///     The probability that a player with the prayer insight is heard by the admins.
    /// </summary>
    public static readonly CVarDef<float> InsightPrayerMessageChance = CVarDef.Create("ps14.insight_prayer_chance", 1.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The probability that a player with the prayer insight is heard by the admins.");

    /// <summary>
    /// The maximum multiplier research entropy can increase research costs by.
    /// </summary>
    public static readonly CVarDef<float> MaxEntropyResearchMultiplier = CVarDef.Create("ps14.entropy_multiplier_max", 2.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The maximum multiplier research entropy can increase research costs by.");

    /// <summary>
    /// The exponential used to scale the entropy calculation.
    /// Larger values result in less penalty for low levels of diversity and more for higher levels of diversity.
    /// </summary>
    public static readonly CVarDef<float> EntropyScalingCoefficient = CVarDef.Create("ps14.entropy_scaling_coeff", 5.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The exponential used to scale the entropy calculation. Larger values result in less penalty for low levels of diversity and more for higher levels of diversity.");

    /// <summary>
    /// The amount of time (in seconds) between rumor market refreshes.
    /// </summary>
    public static readonly CVarDef<float> RumorMarketRefreshSeconds = CVarDef.Create("ps14.rumor_market_refresh_seconds", 0.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The amount of time (in seconds) between rumor market refreshes.");

    /// <summary>
    /// The amount of time (in seconds) until players get their next batch of rumors.
    /// </summary>
    public static readonly CVarDef<float> RumorRefreshSeconds = CVarDef.Create("ps14.rumor_refresh_seconds", 0.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The amount of time (in seconds) until players get their next batch of rumors.");

    /// <summary>
    /// The number of rumors the player recieves each refresh.
    /// </summary>
    public static readonly CVarDef<int> RumorRefreshCount = CVarDef.Create("ps14.rumor_refresh_count", 0, CVar.SERVER | CVar.REPLICATED,
        desc: "The number of rumors the player recieves each refresh.");

    /// <summary>
    /// The amount of time (in seconds) before a spawned rumor grid despawns. 
    /// </summary>
    public static readonly CVarDef<float> RumorGridDespawnSeconds = CVarDef.Create("ps14.rumor_grid_despawn_seconds", 0.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The amount of time (in seconds) before a spawned rumor grid despawns.");

    /// <summary>
    /// The amount of time (in seconds), a player has to revive bodies recovered from a rumor grid.
    /// </summary>
    public static readonly CVarDef<float> RumorReviveSeconds = CVarDef.Create("ps14.rumor_revive_seconds", 0.0f, CVar.SERVER | CVar.REPLICATED,
        desc: "The amount of time (in seconds), a player has to revive bodies recovered from a rumor grid.");

    public static readonly CVarDef<float> RumorCompleteDespawnSeconds = CVarDef.Create("ps14.rumor_complete_despawn_seconds", 300f, CVar.SERVER | CVar.REPLICATED,
        desc: "The amount of time (in seconds) after completing a rumor that a rumor grid will stick around.");

    public static readonly CVarDef<float> RumorGridStationDistance = CVarDef.Create("ps14.rumor_grid_station_distance", 500f, CVar.SERVER | CVar.REPLICATED,
        desc: "The minimum distance from any trade station that a rumor grid may spawn.");
}
