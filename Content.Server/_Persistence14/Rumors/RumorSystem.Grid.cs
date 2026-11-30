using Content.Shared._Persistence14.Log;
using Content.Shared._Persistence14.Rumors;
using Content.Shared._Persistence14.Rumors.Objectives;
using Robust.Shared.Map;

namespace Content.Server._Persistence14.Rumors;

public sealed partial class RumorSystem
{
    private void UpdateGrids()
    {
        var gridQuery = EntityQueryEnumerator<RumorGridComponent>();

        // Delete old grids
        while (gridQuery.MoveNext(out var uid, out var comp))
        {
            if (_timing.CurTime > comp.GridDespawnTime)
            {
                if (!TryDespawnRumorGrid((uid, comp)))
                {
                    LogManager.GetSawmill($"rumor-system").Error($"Unable to despawn rumor grid \"{ToPrettyString(uid)}.");
                    continue;
                }
            }
        }

        // Spawn grids with nearby owners.
        var spawnerQuery = EntityQueryEnumerator<RumorGridSpawnerComponent>();
        while (spawnerQuery.MoveNext(out var uid, out var comp))
        {
            var allNearby = _lookup.GetEntitiesInRange<RumorProximityTriggerComponent>(Transform(uid).Coordinates, comp.SpawnDistance);
            foreach (var owner in allNearby)
            {
                if (!_pid.TryGetId(owner.Owner, out var id) ||
                    id != comp.RumorOwner)
                    continue;

                TrySpawnRumorGrid((uid, comp));
                break; // Each grid should only ever be spawned once.
            }
        }
    }

    private bool TrySpawnRumorGrid(Entity<RumorGridSpawnerComponent> spawner)
    {
        return false;
    }

    private bool TryDespawnRumorGrid(Entity<RumorGridComponent> grid)
    {
        return true;
    }

    private EntityUid SpawnGridSpawner(EntityUid trigger, string rumorId, RumorPrototype rumor, MapCoordinates coordinates)
    {
        var spawnerUid = EntityManager.CreateEntityUninitialized(null, coordinates);

        var spawner = AddComp<RumorGridSpawnerComponent>(spawnerUid);
        spawner.Rumorid = rumorId;
        spawner.RumorPrototype = rumor.ID;
        spawner.RumorOwner = _pid.EnsureId(trigger);
        spawner.SpawnDistance = rumor.SpawnData.SpawnDistance;

        EntityManager.InitializeAndStartEntity(spawnerUid);

        return spawnerUid;
    }

    private bool TryChooseRumorLocation(EntityUid map, Entity<RumorManagerComponent> manager, RumorPrototype rumor, out MapCoordinates coordinates)
    {
        var blockers = GetBlockers();
        coordinates = default!;

        var attempts = 0;
        do
        {
            if (attempts >= rumor.SpawnData.MaxSpawnAttempts)
                return false;
            var pos = _bounds.GetRandomInBounds(map);
            foreach (var blocker in blockers)
            {
                if ((Transform(blocker).Coordinates.Position - pos.Position).LengthSquared() <= blocker.Comp.PreventionDistance * blocker.Comp.PreventionDistance)
                {
                    attempts++;
                    continue;
                }
            }

            coordinates = pos;
            break;
        } while (true);

        return true;
    }

    private IEnumerable<Entity<RumorBlockerComponent>> GetBlockers()
    {
        var blockers = EntityQueryEnumerator<RumorBlockerComponent>();

        while (blockers.MoveNext(out var uid, out var comp))
            yield return (uid, comp);
    }

    public bool TryGetRumorGrid(Entity<RumorTrackerComponent> tracker, out Entity<RumorGridComponent> grid)
    {
        grid = default!;
        if (tracker.Comp.Grid is not { } gridPid)
            return false; // Quite fail cause rumor has no grid and isn't supposed to...

        if (!_pid.TryResolveId(gridPid, out grid))
            return LogManager.GetSawmill("rumor-system").ErrorFalse($"Unable to resolve rumor grid PID.");

        return true;
    }
}