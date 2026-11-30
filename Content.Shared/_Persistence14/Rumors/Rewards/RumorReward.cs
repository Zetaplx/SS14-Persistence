using Robust.Shared.Prototypes;

namespace Content.Shared._Persistence14.Rumors;

[ImplicitDataDefinitionForInheritors]
public abstract partial class RumorReward
{
    [Dependency] protected IEntityManager EntityManager = default!;
    [Dependency] protected IPrototypeManager PrototypeManager = default!;

    public void Initialize()
    {
        IoCManager.InjectDependencies(this);
    }
    public abstract void ApplyReward(EntityUid user, float modifier);
}