namespace Content.Shared._Persistence14.Rumors.Objectives;

public abstract partial class RumorObjectiveComponent : Component
{
    [DataField]
    public bool Completed = false;
}