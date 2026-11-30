using Content.Server.Movement.Systems;
using Content.Shared._Persistence14.CCVars;
using Content.Shared._Persistence14.PersistentIdentifier;
using Content.Shared._Persistence14.Rumors;
using Content.Shared.EntityConditions;
using Robust.Server.GameObjects;
using Robust.Shared.Configuration;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server._Persistence14.Rumors;

public sealed partial class RumorSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private PersistentIdentifierSystem _pid = default!;
    [Dependency] private IConfigurationManager _cfg = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private MapBoundsSystem _bounds = default!;
    [Dependency] private SharedEntityConditionsSystem _conditions = default!;
    [Dependency] private TransformSystem _transform = default!;

    private TimeSpan _rumorCompleteDespawnTime = TimeSpan.Zero;

    public override void Initialize()
    {
        Subs.CVar(_cfg, PersistenceCVars.RumorCompleteDespawnSeconds, (x) => _rumorCompleteDespawnTime = TimeSpan.FromSeconds(x), invokeImmediately: true);
    }

    public override void Update(float frameTime)
    {
        UpdateAssignment();
        UpdateGrids();
    }

    public bool TryGetTrackerById(string rumorId, out Entity<RumorTrackerComponent> tracker)
    {
        tracker = default!;

        var query = EntityQueryEnumerator<RumorTrackerComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (comp.RumorId != rumorId)
                continue;

            tracker = (uid, comp);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Spawns a rumor tracker entity for the rumor and parents it to the user.
    /// </summary>
    private Entity<RumorTrackerComponent> SpawnRumorTracker(EntityUid user, string rumorId, RumorPrototype prototype)
    {
        var trackerUid = EntityManager.CreateEntityUninitialized(null, Transform(user).Coordinates);

        var tracker = AddComp<RumorTrackerComponent>(trackerUid);
        tracker.RumorId = rumorId;
        tracker.TotalObjectives = prototype.ObjectiveComponents.Count;
        tracker.CompletedObjectives = 0;
        tracker.Grid = null;

        EntityManager.AddComponents(trackerUid, prototype.ObjectiveComponents);
        EntityManager.InitializeAndStartEntity(trackerUid);
        _transform.SetParent(trackerUid, user);
        return (trackerUid, tracker);
    }
}