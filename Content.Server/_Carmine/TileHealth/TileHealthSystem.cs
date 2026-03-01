using System.Linq;
using Content.Server.Atmos.Components;
using Content.Shared.Maps;
using Robust.Server.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics.Events;
using Robust.Shared.Utility;

namespace Content.Server._Carmine.TileHealth;


/// <summary>
/// This handles everything relating to tiles having health. In CARMINE this is used for shipguns hitting tiles and not much else.
/// This is mostly based of fof AtmosSystem + GridAtmosphereComponent + TileAtmosphere, but is a lot simpler because it only needs to store a mutable health value and not much else.
/// </summary>
public sealed class TileHealthSystem : EntitySystem
{
    [Dependency] private readonly MapSystem _mapSystem = default!;
    [Dependency] private readonly ITileDefinitionManager _tileDefinitionManager = default!;
    public override void Initialize()
    {
        // to avoid duplicate event subscription, we do this in AutomaticAtmosSystem.cs
        // SubscribeLocalEvent<MapGridComponent, MassDataChangedEvent>(OnMassDataChanged);
        SubscribeLocalEvent<GridTileHealthComponent, ComponentInit>(OnGridTileHealthInit);
        SubscribeLocalEvent<GridTileHealthComponent, ComponentStartup>(OnGridTileHealthStartup);
        SubscribeLocalEvent<GridTileHealthComponent, GridSplitEvent>(OnGridSplit);
        SubscribeLocalEvent<GridTileHealthComponent, TileChangedEvent>(OnTileChanged);
    }

    //////// haha this is actually done in AutomaticAtmosSystem but leaving it here so you see what it does
    /// <summary>
    /// Adds a GridTileHealthComponent to any grid that doesn't have one already. Copies the functiojnality of AutomaticAtmosSystem.
    /// I don't know why it only does it above a certain mass threshold, but I assume we don't need it here because this system is featherweight compared to atmos.
    /// </summary>
    /// <param name="ent"></param>
    /// <param name="ev"></param>
    // private void OnMassDataChanged(Entity<MapGridComponent> ent, ref MassDataChangedEvent ev)
    // {
    //     if (!TryComp<GridTileHealthComponent>(ent, out var gridTileHealth))
    //     {
    //         AddComp<GridTileHealthComponent>(ent);
    //         Log.Info($"Giving grid {ent} GridTileHealthComponent.");
    //     }

    //     AddComp<GridTileHealthComponent>(ent);
    //     Log.Info($"Giving grid {ent} GridTileHealthComponent.");

    //     return;
    // }

    /// <summary>
    /// When a new GridTileHealthComponent is init'd, we set the GridIndex of each TileHealth in its Tiles dict (to the grid's uid).
    /// PART 1/2 OF TILE SETUP
    /// </summary>
    private void OnGridTileHealthInit(EntityUid uid, GridTileHealthComponent component, ComponentInit args)
    {
        foreach (var tile in component.Tiles.Values)
        {
            tile.GridIndex = uid;
        }
    }

    /// <summary>
    /// Post-initialization, we fill out the tile healths of the GridTileHealthComponent.
    /// PART 2/2 OF TILE SETUP
    /// </summary>
    private void OnGridTileHealthStartup(EntityUid uid, GridTileHealthComponent component, ComponentStartup args)
    {
        if (!TryComp(uid, out MapGridComponent? mapGrid)) //This should never happen, but just in case...!
            return;

        var enumerator = _mapSystem.GetAllTilesEnumerator(uid, mapGrid); //grab all tiles on this grid
        while (enumerator.MoveNext(out var tile))
        {
            var gridIndices = tile.Value.GridIndices;

            var tileDef = (ContentTileDefinition)_tileDefinitionManager[tile.Value.Tile.TypeId];

            component.Tiles.Add(gridIndices, new TileHealth(uid, gridIndices, tileDef.TileMaxHealth));
        }
    }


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

            while (enumerator.MoveNext(out var tile))
            {
                var indices = tile.Value.GridIndices;

                if (!originalGridHealth.Tiles.TryGetValue(indices, out var tileHealth))
                    continue;

                if (!newGridHealth.Tiles.TryGetValue(indices, out var newTileHealth)) //atmossystem does this. idk why and TODO: see if gridsplit works when removing this
                    continue;

                newTileHealth.Health = tileHealth.Health;
            }
        }
    }

    /// <summary>
    /// this function handles the grid health stuff when a tile changes. look at the comments for the switch case to figure out which
    /// </summary>
    private void OnTileChanged(EntityUid uid, GridTileHealthComponent gridHealth, ref TileChangedEvent args)
    {
        foreach (var change in args.Changes)
        {
            var indices = change.GridIndices;
            switch ((change.OldTile, change.NewTile))
            {
                case ({ } oldTile, { } newTile) when oldTile == Tile.Empty && newTile == Tile.Empty:
                    // empty, empty - this should never happen cuz it's space -> space.
                    Logger.Warning($"TileChangedEvent for grid {uid} had a change where both the old and new tile were empty. This should never happen!");
                    break;

                case ({ } oldTile, { } newTile) when oldTile == Tile.Empty && newTile != Tile.Empty:
                    // empty, not empty - we have placed down a new tile.
                    Logger.Info($"Tile at {indices} on grid {uid} was empty and is now not empty.");
                    var tileDefCase1 = (ContentTileDefinition)_tileDefinitionManager[change.NewTile.TypeId];
                    gridHealth.Tiles.Add(indices, new TileHealth(uid, indices, tileDefCase1.TileMaxHealth)); //TODO: fix tile health
                    break;

                case ({ } oldTile, { } newTile) when oldTile != Tile.Empty && newTile == Tile.Empty:
                    // not empty, empty - tile has been removed and it's space now.
                    Logger.Info($"Tile at {indices} on grid {uid} was not empty and is now empty.");
                    gridHealth.Tiles.Remove(indices);
                    break;

                case ({ } oldTile, { } newTile) when oldTile != Tile.Empty && newTile != Tile.Empty:
                    // not empty, not empty - tile has changed due to something being placed on top / getting destroyed and reverting to its BaseTurf.
                    Logger.Info($"Tile at {indices} on grid {uid} was not empty and is now not empty.");
                    var tileDefCase2 = (ContentTileDefinition)_tileDefinitionManager[change.NewTile.TypeId];
                    SetTileHealth(uid, gridHealth, indices, tileDefCase2.TileMaxHealth); //TODO: fix tile health
                    break;
            }
        }
    }

    /// <summary>
    /// helper function that grabs an existing tileHealth at those indices, and if not, adds that tile to the grid health component.
    /// </summary>
    private TileHealth GetOrNewTile(EntityUid owner, GridTileHealthComponent gridHealth, Vector2i index)
    {
        var tile = gridHealth.Tiles.GetOrNew(index, out var existing);
        if (existing)
            return tile;

        tile.GridIndex = owner;
        tile.GridIndices = index;
        tile.Health = 999; //TODO: figure out what to do about this health value for getting NEW tiles, or figure out if we ever even get NEW tiles.
        return tile;
    }
    /// <summary>
    /// Modify tile HP by the specified amount. Negative = repair, positive = damage.
    /// </summary>
    public void ModifyTileHealth(EntityUid grid, GridTileHealthComponent gridHealthComp, Vector2i indices, int damage)
    {
        var tile = GetOrNewTile(grid, gridHealthComp, indices);
        tile.Health -= damage;
    }
    /// <summary>
    /// Set the tile HP to this exact amount.
    /// </summary>

    public void SetTileHealth(EntityUid grid, GridTileHealthComponent gridHealthComp, Vector2i indices, int newHealth)
    {
        var tile = GetOrNewTile(grid, gridHealthComp, indices);
        tile.Health = newHealth;
    }
    public int GetTileHealth(EntityUid grid, GridTileHealthComponent gridHealthComp, Vector2i indices)
    {
        var tile = GetOrNewTile(grid, gridHealthComp, indices);
        return tile.Health;
    }

}
