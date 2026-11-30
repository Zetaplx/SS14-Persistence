namespace Content.Shared._Persistence14.Rumors;

[RegisterComponent]
public sealed partial class RumorBlockerComponent : Component
{
    [DataField]
    public float PreventionDistance = 500f;

    [DataField]
    public bool FollowCVar = true;
}