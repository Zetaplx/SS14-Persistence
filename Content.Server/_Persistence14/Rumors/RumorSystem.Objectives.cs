using Content.Server._Persistence14.Rumors.Objectives;
using Content.Shared._Persistence14.Rumors;

namespace Content.Server._Persistence14.Rumors;

public sealed partial class RumorSystem
{
    [SubscribeLocalEvent]
    public void OnObjectiveCompleted(ref RumorObjectiveCompletedEvent args)
    {
        if (!TryGetTrackerById(args.RumorId, out var tracker))
        {
            LogManager.GetSawmill("rumor-system").Error($"Unable to find rumor tracker for ID \"{args.RumorId}\".");
            return;
        }

        tracker.Comp.CompletedObjectives++;

        if (tracker.Comp.CompletedObjectives < tracker.Comp.TotalObjectives)
            return;

        PayoutRewards(args.RumorId);
        if (TryGetRumorGrid(tracker, out var grid))
        {
            grid.Comp.GridDespawnTime = _timing.CurTime + _rumorCompleteDespawnTime;
            // TODO: Tell owners that this grid is gonna dip in a few minutes.
        }

        QueueDel(tracker.Owner); // Tracker is done for.
    }


}