using Content.Server._Persistence14.Rumors.Objectives;
using Content.Shared._Persistence14.Log;
using Content.Shared._Persistence14.Rumors;
using Robust.Shared.Prototypes;

namespace Content.Server._Persistence14.Rumors;

public sealed partial class RumorSystem
{
    /// <summary>
    /// Pays out rewards to all owners of the rumor.
    /// </summary>
    public void PayoutRewards(string rumorId)
    {
        var managerQuery = EntityQueryEnumerator<RumorManagerComponent>();

        while (managerQuery.MoveNext(out var uid, out var comp))
        {
            // Primary completer(s) get full credit.
            if (comp.ActiveRumors.TryGetValue(rumorId, out var proto))
            {
                if (!TryApplyRumorRewards((uid, comp), proto, 1f))
                {
                    LogManager.GetSawmill("rumor-system").Error($"Unable to apply rumor reward for rumor \"{proto}\" to user \"{ToPrettyString(uid)}\"");
                    continue;
                }
            }
            // Transferees get half credit.
            else if (comp.TransferedRumors.TryGetValue(rumorId, out proto))
            {
                if (!TryApplyRumorRewards((uid, comp), proto, 0.5f))
                {
                    LogManager.GetSawmill("rumor-system").Error($"Unable to apply transfered rumor reward for rumor \"{proto}\" to user \"{ToPrettyString(uid)}\"");
                    continue;
                }
            }

            // TODO: This doesn't make *much* sense with the concenpt of joint completion and multiple completers, but the scaffolding should work for either.
        }
    }

    /// <summary>
    /// Attempts to apply the rumor's rewards to a specific manager.
    /// </summary>
    private bool TryApplyRumorRewards(Entity<RumorManagerComponent> manager, ProtoId<RumorPrototype> rumorProtoId, float modifier)
    {
        var rumor = ProtoMan.Index(rumorProtoId);
        if (rumor.Rewards.Count <= 0)
            return LogManager.GetSawmill("rumor-system").ErrorFalse($"Rumor prototype has no defined rewards to provide.");

        foreach (var reward in rumor.Rewards)
        {
            reward.Initialize();
            reward.ApplyReward(manager.Owner, modifier); // TODO: Should be the actual entity... probably... maybe. Right?
        }

        return true;
    }
}