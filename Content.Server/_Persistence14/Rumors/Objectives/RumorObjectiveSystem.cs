using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using Content.Shared._Persistence14.Rumors;
using Content.Shared._Persistence14.Rumors.Objectives;

namespace Content.Server._Persistence14.Rumors.Objectives;

public abstract partial class RumorObjectiveSystem<TComp> : EntitySystem where TComp : RumorObjectiveComponent
{
    public override void Initialize()
    {
        // Can't use the fancy new attributes on generic fields like this. :(
        SubscribeLocalEvent<TComp, RumorActivatedEvent>(OnActivated);
        SubscribeLocalEvent<TComp, RumorGridSpawnedEvent>(OnGridSpawn);
    }

    protected virtual void OnActivated(EntityUid uid, TComp comp, ref RumorActivatedEvent args) { }
    protected virtual void OnGridSpawn(EntityUid uid, TComp comp, ref RumorGridSpawnedEvent args) { }

    protected void CompleteObjective(Entity<RumorTrackerComponent?, TComp> ent)
    {
        if (!Resolve(ent.Owner, ref ent.Comp1))
            return;

        if (ent.Comp2.Completed)
            return; // Don't broadcast if already completed.
        ent.Comp2.Completed = true;

        var ev = new RumorObjectiveCompletedEvent()
        {
            RumorId = ent.Comp1.RumorId,
        };
        RaiseLocalEvent(ref ev);
    }

    protected void RevokeObjective(Entity<RumorTrackerComponent?, TComp> ent)
    {
        if (!Resolve(ent.Owner, ref ent.Comp1))
            return;

        if (!ent.Comp2.Completed)
            return; // Can't revoke an uncompleted objective

        var ev = new RumorObjectiveRevokeEvent()
        {
            RumorId = ent.Comp1.RumorId,
        };
        RaiseLocalEvent(ref ev);
    }
}

[ByRefEvent]
public sealed partial class RumorObjectiveCompletedEvent
{
    public required string RumorId;
}

[ByRefEvent]
public sealed partial class RumorObjectiveRevokeEvent
{
    public required string RumorId;
}

[ByRefEvent]
public sealed partial class RumorActivatedEvent
{
    public required string RumorId;
}

[ByRefEvent]
public sealed partial class RumorGridSpawnedEvent
{
    public required EntityUid GridUid;
}

[ByRefEvent]
public sealed partial class ValidateRumorObjectiveEvent : CancelEventArgs
{
    public readonly EntityUid User;
    public EntityUid? Station = null;
}