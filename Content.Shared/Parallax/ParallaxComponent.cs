using JetBrains.Annotations;
using Robust.Shared.GameStates;

namespace Content.Shared.Parallax;

/// <summary>
/// Handles per-map parallax //carmine edit: also applied to players for space biome parallax
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class ParallaxComponent : Component
{
    // I wish I could use a typeserializer here but parallax is extremely client-dependent.
    [DataField, AutoNetworkedField]
    public string Parallax = "Default";
    // hullrot edit
    //for smooth change between old and new parallax
    [DataField, AutoNetworkedField]
    public string? SwappedParallax;

    [AutoNetworkedField, ViewVariables(VVAccess.ReadWrite)]
    public float SwapDuration; //in seconds

    [AutoNetworkedField, ViewVariables(VVAccess.ReadWrite)]
    public float SwapTimer;
    [ViewVariables(VVAccess.ReadWrite)]
    public bool IsSwapping => SwappedParallax != null;
    // Hullrot edit end
}
