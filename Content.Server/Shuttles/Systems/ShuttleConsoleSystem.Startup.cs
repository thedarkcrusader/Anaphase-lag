// CARMINE: PORT FROM MONOLITH BEGIN
using Content.Server.Shuttles.Components;
using Content.Shared.Shuttles.BUIStates;

namespace Content.Server.Shuttles.Systems;

public sealed partial class ShuttleConsoleSystem
{
    /// <summary>
    /// Called when the shuttle console component starts up.
    /// </summary>
    /// <param name="uid">Entity UID of the console</param>
    /// <param name="component">The ShuttleConsoleComponent</param>
    /// <param name="args">Event arguments</param>
    private void OnConsoleStartup(EntityUid uid, ShuttleConsoleComponent component, ComponentStartup args)
    {
        // Update the state when console starts up
        DockingInterfaceState? dockState = null;
        UpdateState(uid, ref dockState);
    }
}
// CARMINE: PORT FROM MONOLITH END
