using Content.Shared._Persistence14.Rumors.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._Persistence14.Rumors;

[RegisterComponent]
public sealed partial class RumorManagerComponent : Component
{
    /// <summary>
    /// Currenly owned rumors with active trackers that can be completed by a player.
    /// </summary>
    [DataField]
    public Dictionary<string, ProtoId<RumorPrototype>> ActiveRumors = new();

    /// <summary>
    /// Rumors that the player originally owned, but have been transfered to another player. Receives partial credit upon completion.
    /// </summary>
    [DataField]
    public Dictionary<string, ProtoId<RumorPrototype>> TransferedRumors = new();

    /// <summary>
    /// The maximum number of active rumors the user may have at once.
    /// </summary>
    [DataField]
    public int MaxActiveRumors = 4;
}