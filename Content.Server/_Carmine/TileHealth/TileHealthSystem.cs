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

        // foreach (var indices in component.Tiles.Keys)
        // {
        //     component.InvalidatedCoords.Add(indices);
        // }

        var enumerator = _mapSystem.GetAllTilesEnumerator(uid, mapGrid); //grab all tiles on this grid
        while (enumerator.MoveNext(out var tile))
        {
            var gridIndices = tile.Value.GridIndices;

            //// ASS BACKWARDS WAY OF DOING THIS, uncomment if the clean version doesn't work.
            //// this version is like a 1:1 copy of how atmos does it but we dont need all this
            // if (!_mapSystem.TryGetTile(mapGrid, gridIndices, out var rawTile))  //try to grab the raw tile data. we need this to navigate to the ContentTileDefinition
            // {                                                                   //but this might be an ass backwards way of doing it. i'm just copying what atmos does
            //     Log.Warning($"Failed to get tile at {gridIndices} on grid {uid}");
            //     continue;
            // }
            // var tileDef = (ContentTileDefinition)_tileDefinitionManager[rawTile.TypeId];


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

                // This split event happens *before* the spaced tiles have been invalidated, therefore we can still
                // access their gas data. On the next atmos update tick, these tiles will be spaced. Poof!
                if (!originalGridHealth.Tiles.TryGetValue(indices, out var tileHealth))
                    continue;

                // The new grid atmosphere has been initialized, meaning it has all the needed TileAtmospheres...
                if (!newGridHealth.Tiles.TryGetValue(indices, out var newTileHealth))
                    // Let's be honest, this is really not gonna happen, but just in case...!
                    continue;

                // Copy a bunch of data over... Not great, maybe put this in TileAtmosphere?
                newTileHealth.Health = tileHealth.Health;
            }
        }
    }


    private TileHealth GetOrNewTile(EntityUid owner, GridTileHealthComponent gridHealth, Vector2i index)
    {
        var tile = gridHealth.Tiles.GetOrNew(index, out var existing);
        if (existing)
            return tile;

        tile.GridIndex = owner;
        tile.GridIndices = index;
        tile.Health = 100; //default health, just in case this ever returns a new tile.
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
