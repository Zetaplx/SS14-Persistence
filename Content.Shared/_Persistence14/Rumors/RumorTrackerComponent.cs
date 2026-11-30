using Content.Shared._Persistence14.PersistentIdentifier.Reference;

namespace Content.Shared._Persistence14.Rumors;

/// <summary>
/// Identifies an entity which is set up to track the completion and progress of a specific rumor. This entity will also contain other <see cref="RumorObjectiveComponent"/>s,
/// which must be completed in order for the rumor to complete.
/// </summary>
[RegisterComponent]
public sealed partial class RumorTrackerComponent : Component
{
    [DataField]
    public string RumorId;

    [DataField]
    public int TotalObjectives;

    [DataField]
    public int CompletedObjectives;

    [DataField]
    public PersistentEntityReference? Grid = null;

    [DataField]
    public PersistentEntityReference? GridSpawner = null;
}