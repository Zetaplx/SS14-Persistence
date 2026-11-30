using Content.Shared._Persistence14.PersistentIdentifier.Reference;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._Persistence14.Rumors;

[RegisterComponent]
public sealed partial class RumorGridComponent : Component
{
    /// <summary>
    /// The time at which the grid will despawn.
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer))]
    public TimeSpan GridDespawnTime = TimeSpan.FromSeconds(0);

    /// <summary>
    /// A list of entities owned by the rumor grid that should be despawned when th egrid is despawned.
    /// </summary>
    [DataField]
    public List<PersistentEntityReference> OwnedEntities = new();
}