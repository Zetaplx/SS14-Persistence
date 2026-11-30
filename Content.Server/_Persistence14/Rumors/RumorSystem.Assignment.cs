using System.Linq;
using Content.Shared._Persistence14.Log;
using Content.Shared._Persistence14.Rumors;

namespace Content.Server._Persistence14.Rumors;

public sealed partial class RumorSystem
{
    public bool TryAssignRumor(Entity<RumorManagerComponent> user, RumorPrototype rumor, EntityUid trigger, EntityUid? station)
    {
        if (user.Comp.ActiveRumors.Count >= user.Comp.MaxActiveRumors)
            return false; // Can't add a rumor if at max capacity.

        if (Transform(user).MapUid is not { } mapId)
            return false; // Can't assign a rumor to a user not on a map... TODO: Multi Map Support

        foreach (var condition in rumor.AssignmentConditions)
        {
            if (!_conditions.TryCondition(user, condition)) // TODO: Make this target the player, not necessarily the manager.
                return false; // User failed condition.
        }

        // TODO: Get possible stations, pick a valid one. If no valid stations, return false.

        var id = GetRumorId(user, rumor);
        var tracker = SpawnRumorTracker(user, id, rumor);

        if (rumor.SpawnData.GridSpawnCount > 0)
        {
            if (!TryChooseRumorLocation(mapId, user, rumor, out var coords))
            {
                LogManager.GetSawmill("rumor-system").Error($"Unable to find spawn location for rumor \"{rumor.ID}\".");
                QueueDel(tracker);
                return false;
            }
            var gridSpawner = SpawnGridSpawner(trigger, id, rumor, coords);
            tracker.Comp.GridSpawner = _pid.EnsureId(gridSpawner);
        }

        user.Comp.ActiveRumors[id] = rumor.ID;
        return true;
    }

    public bool TryTransferRumor(Entity<RumorManagerComponent> from, Entity<RumorManagerComponent> to, string rumorId)
    {
        if (!from.Comp.ActiveRumors.TryGetValue(rumorId, out var rumor))
            return false; // Can't transfer a rumor you don't have.

        if (to.Comp.ActiveRumors.ContainsKey(rumorId))
            return false; // Can't tranfer a duplicate rumor. TODO: Better collision protection. Maybe a global registry for ID creation?

        if (!TryGetTrackerById(rumorId, out var tracker))
            return LogManager.GetSawmill("rumor-system").ErrorFalse($"Attempted to transfer rumor \"{rumorId}\" without a valid tracker."); ;

        from.Comp.TransferedRumors.Add(rumorId, rumor);
        to.Comp.ActiveRumors.Add(rumorId, rumor);
        from.Comp.ActiveRumors.Remove(rumorId);

        if (tracker.Comp.GridSpawner is { } gridSpawner &&
            _pid.TryResolveId<RumorGridSpawnerComponent>(gridSpawner, out var gridSpawnerEnt))
        {
            gridSpawnerEnt.Comp.RumorOwner = _pid.EnsureId(to.Owner);
        }

        return true;
    }

    public bool TryCancelRumor(Entity<RumorManagerComponent> user, string rumorId)
    {
        return true;
    }

    private string GetRumorId(Entity<RumorManagerComponent> manager, RumorPrototype rumor)
    {
        var prefix = rumor.IdInitials;

        var id = "";
        do
        {
            var suffix = _random.Next(1, 10000).ToString().PadLeft(4, '0');
            id = $"{prefix}-{suffix}";
        } while (manager.Comp.ActiveRumors.ContainsKey(id) || manager.Comp.TransferedRumors.ContainsKey(id)); // This feels like a dumb way to do this...
        return id;
    }

    private void UpdateAssignment()
    {

    }
}