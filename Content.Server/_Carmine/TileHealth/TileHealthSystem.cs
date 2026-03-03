using Content.Shared._Carmine.TileHealth;
using Robust.Shared.Map.Components;

namespace Content.Server._Carmine.TileHealth;


/// <summary>
/// This handles everything relating to tiles having health. In CARMINE this is used for shipguns hitting tiles and not much else.
/// This is mostly based of fof AtmosSystem + GridAtmosphereComponent + TileAtmosphere, but is a lot simpler because it only needs to store a mutable health value and not much else.
/// NOTE: this server variant only handles grid splitting because that's a serverside event. MOST of the logic is in shared.
/// TODO:ideally this should handle everything regarding tiles being damaged, and other systems just do ModifyTileHealth.
/// </summary>
public sealed class TileHealthSystem : EntitySystem
{
    [Dependency] private readonly SharedMapSystem _mapSystem = default!;
    [Dependency] private readonly SharedTileHealthSystem _sharedTileHealthSystem = default!;
    private const int EmptyTileHealth = -1; //used to mark "empty" tiles and for comparescent purposes.
    public override void Initialize()
    {
        //go look in SharedTileHealthSystem for everything else
        SubscribeLocalEvent<GridTileHealthComponent, GridSplitEvent>(OnGridSplit);
    }

    /// <summary>
    /// This handles transferring damage values to tiles, if grids split apart.
    /// </summary>
    private void OnGridSplit(EntityUid uid, GridTileHealthComponent originalGridHealth, ref GridSplitEvent args)
    {
        foreach (var newGrid in args.NewGrids)
        {
            // Make extra sure this is a valid grid.
            if (!TryComp(newGrid, out MapGridComponent? mapGrid))
                continue;

            // If the new split grid has an health set already somehow, use that. Otherwise, add a new one.
            if (!TryComp(newGrid, out GridTileHealthComponent? newGridHealth))
                newGridHealth = AddComp<GridTileHealthComponent>(newGrid);

            // We assume the tiles on the new grid have the same coordinates as they did on the old grid...
            var enumerator = _mapSystem.GetAllTilesEnumerator(newGrid, mapGrid);

            //purpose of this is to translate health & damage values to the new set
            while (enumerator.MoveNext(out var tile))
            {
                var indices = tile.Value.GridIndices;
                var oldTileHealth = _sharedTileHealthSystem.GetTileHealth(originalGridHealth, indices);//fetching it here so we don't fetch it twice
                if (oldTileHealth == EmptyTileHealth)
                    continue;

                if (_sharedTileHealthSystem.GetTileHealth(newGridHealth, indices) == EmptyTileHealth)
                    continue;

                _sharedTileHealthSystem.SetTileHealth(newGridHealth, indices, oldTileHealth);
            }
        }
    }
}
