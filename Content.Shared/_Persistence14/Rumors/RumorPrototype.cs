using Content.Shared._Persistence14.Rumors.Prototypes;
using Content.Shared.EntityConditions;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype.Array;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Generic;
using Robust.Shared.Utility;

namespace Content.Shared._Persistence14.Rumors;

[Prototype]
public sealed partial class RumorPrototype : IPrototype, IInheritingPrototype
{
    #region Boilerplate
    /// <inheritdoc/>
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <inheritdoc/>
    [ParentDataField(typeof(AbstractPrototypeIdArraySerializer<RumorPrototype>))]
    public string[]? Parents { get; private set; } = [];

    /// <inheritdoc/>
    [AbstractDataField]
    public bool Abstract { get; private set; } = false;
    #endregion

    [DataField]
    public LocId Name = default!;

    [DataField]
    public LocId Description = default!;

    /// <summary>
    /// The starting initials for the rumor, should *probably* be the abbreviation for the rumor's faction... but not sure.
    /// </summary>
    [DataField]
    public LocId IdInitials = default!;

    [IncludeDataField]
    public RumorSpawnData SpawnData = default!;

    /// <summary>
    /// Conditions which must be true for an assignee to be assigned this rumor.
    /// </summary>
    [DataField]
    public List<EntityCondition> AssignmentConditions = new();

    /// <summary>
    /// Conditions which must be true of the station for this rumor to be assigned.
    /// </summary>
    [DataField]
    public List<EntityCondition> StationConditions = new();

    /// <summary>
    /// The rewards to be applied upon completing all rumor objectives
    /// </summary>
    [DataField]
    public List<RumorReward> Rewards = new();

    /// <summary>
    /// The components to be attached to the RumorTracker when spawned.
    /// </summary>
    [DataField("objectives")]
    public ComponentRegistry ObjectiveComponents = new();
}

[DataDefinition]
public sealed partial class RumorSpawnData
{
    /// <summary>
    /// The list of viable grids that may be spawned.
    /// </summary>
    [DataField]
    public List<ResPath> PossibleGridSpawns = new();
    /// <summary>
    /// The number of grids that should be spawned from <see cref="PossibleGridSpawns"/>
    /// </summary>
    [DataField]
    public int GridSpawnCount = 1;

    /// <summary>
    /// The radius about the center in which the grid will attempt to spawn.
    /// First attempt is always at center.
    /// </summary>
    [DataField]
    public float GridSpawnRadius = 50f;
    /// <summary>
    /// The number of attempts the spawner will try before failing to spawn the grid.
    /// </summary>
    [DataField]
    public int MaxSpawnAttempts = 50;

    /// <summary>
    /// The distance at which a <see cref="RumorProximityTriggerComponent"/>> will spawn the grid.
    /// </summary>
    [DataField]
    public float SpawnDistance = 50f;

    /// <summary>
    /// The amount of additional distance the grid should give for any spawn prevention calculations.
    /// </summary>
    [DataField]
    public float GridRadius = 0f;

    /// <summary>
    /// The length of time the grid will stick around after having been spawned. If null, grid is indefinite.
    /// </summary>
    [DataField]
    public TimeSpan? GridDuration = TimeSpan.FromMinutes(10);
}