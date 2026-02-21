using JetBrains.Annotations;
using Robust.Shared.GameStates;

namespace Content.Client._Carmine.Parallax;

/// <summary>
/// Handles clientside parallax for travelling between space biomes.
/// Should be overridden by the shared parallaxcomponent
/// THIS IS APPLIED TO PLAYER ENTITIES ON THE CLIENT, NOT ON MAPS OR ANYTHING ELSE!!!
/// </summary>
[RegisterComponent]
public sealed partial class SpaceBiomeParallaxComponent : Component
{
    [DataField, AutoNetworkedField]
    public string Parallax = "Default";
    //for smooth change between old and new parallax
    [DataField, AutoNetworkedField]
    public string? SwappedParallax;

    [AutoNetworkedField, ViewVariables(VVAccess.ReadWrite)]
    public float SwapDuration; //in seconds

    [AutoNetworkedField, ViewVariables(VVAccess.ReadWrite)]
    public float SwapTimer;
    [ViewVariables(VVAccess.ReadWrite)]
    public bool IsSwapping => SwappedParallax != null;
}
