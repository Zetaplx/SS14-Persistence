using Content.Shared._Persistence14.CCVars;
using Content.Shared._Persistence14.Rumors;
using Robust.Shared.Configuration;

namespace Content.Server._Persistence14.Rumors;

public sealed partial class RumorBlockerSystem : EntitySystem
{
    [Dependency] IConfigurationManager _cfg = default!;

    public override void Initialize()
    {
        var query = EntityQueryEnumerator<RumorBlockerComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (comp.FollowCVar)
                Subs.CVar(_cfg, PersistenceCVars.RumorGridStationDistance, (x) => comp.PreventionDistance = x, true);
        }
    }
}