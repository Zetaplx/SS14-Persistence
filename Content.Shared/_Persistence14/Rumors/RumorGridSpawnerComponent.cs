using Robust.Shared.Prototypes;
using Content.Shared._Persistence14.Rumors.Prototypes;
using Content.Shared._Persistence14.PersistentIdentifier.Reference;
using Content.Shared._Persistence14.PersistentIdentifier;

namespace Content.Shared._Persistence14.Rumors;

[RegisterComponent]
public sealed partial class RumorGridSpawnerComponent : Component
{
    [DataField]
    public float SpawnDistance = 50f;


    [DataField]
    public string Rumorid = default!;
    [DataField]
    public ProtoId<RumorPrototype> RumorPrototype = default!;

    [DataField]
    public PersistentEntityReference RumorOwner = PersistentIdentifierSystem.EmptyId;
}