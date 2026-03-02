using System.Diagnostics.CodeAnalysis;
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
/// TODO: handle making a new CanHitFloor component for projectiles & dealing damage to floors
/// TODO: handle repairing floors with a welder
/// TODO: look at DirectionalTilingSystem and make a decal appear on tiles that have been damaged, and remove it once repaired
/// TODO: refactor ExplosionSystem.Processing so that it pings this system to deal damage & replace tiles, rather than doing the logic there.
/// ideally this should handle everything regarding tiles being damaged, and other systems just do ModifyTileHealth.
/// </summary>
public sealed class TileHealthSystem : EntitySystem
{
    [Dependency] private readonly MapSystem _mapSystem = default!;
    [Dependency] private readonly ITileDefinitionManager _tileDefinitionManager = default!;
    private const int EmptyTileHealth = -1; //used to mark "empty" tiles and for comparescent purposes.
    public override void Initialize()
    {
        // to avoid duplicate event subscription, we do this in AutomaticAtmosSystem.cs
        // SubscribeLocalEvent<MapGridComponent, MassDataChangedEvent>(OnMassDataChanged);
        // SubscribeLocalEvent<GridTileHealthComponent, ComponentInit>(OnGridTileHealthInit);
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
    //     ... (unrelated atmos stuff)
    //     return;
    // }

    /// <summary>
    /// Post-initialization, we fill out the tile healths of the GridTileHealthComponent.
    /// </summary>
    private void OnGridTileHealthStartup(EntityUid uid, GridTileHealthComponent component, ComponentStartup args)
    {
        if (!TryComp(uid, out MapGridComponent? mapGrid))
            return;

        var enumerator = _mapSystem.GetAllTilesEnumerator(uid, mapGrid); //grab all tiles on this grid
        while (enumerator.MoveNext(out var tile))
        {
            if (tile == null)
                continue;
            var gridIndices = tile.Value.GridIndices;

            var tileDef = (ContentTileDefinition)_tileDefinitionManager[tile.Value.Tile.TypeId];

            var chunk = GetCreateChunk(component, gridIndices);

            var rel = GetRelativeIndices(gridIndices, component.ChunkSize);
            chunk.TileHealths[rel.X + rel.Y * component.ChunkSize] = tileDef.TileMaxHealth; //they spawn with full hp
        }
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
                var oldTileHealth = GetTileHealth(originalGridHealth, indices);//fetching it here so we don't fetch it twice
                if (oldTileHealth == EmptyTileHealth)
                    continue;

                if (GetTileHealth(newGridHealth, indices) == EmptyTileHealth)
                    continue;

                SetTileHealth(newGridHealth, indices, oldTileHealth);
            }
        }
    }

    /// <summary>
    /// This function handles different behaviours related to GridTileHealthComponent, when a tile changes (destroyed/replaced).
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
                    //Logger.Info($"Tile at {indices} on grid {uid} was empty and is now not empty.");
                    var tileDefCase1 = (ContentTileDefinition)_tileDefinitionManager[change.NewTile.TypeId];
                    SetTileHealth(gridHealth, indices, tileDefCase1.TileMaxHealth); //TODO: fix tile health
                    break;

                case ({ } oldTile, { } newTile) when oldTile != Tile.Empty && newTile == Tile.Empty:
                    // not empty, empty - tile has been removed and it's space now.
                    //Logger.Info($"Tile at {indices} on grid {uid} was not empty and is now empty.");
                    SetTileHealth(gridHealth, indices, EmptyTileHealth);
                    break;

                case ({ } oldTile, { } newTile) when oldTile != Tile.Empty && newTile != Tile.Empty:
                    // not empty, not empty - tile has changed due to something being placed on top / getting destroyed and reverting to its BaseTurf.
                    //Logger.Info($"Tile at {indices} on grid {uid} was not empty and is now not empty.");
                    var tileDefCase2 = (ContentTileDefinition)_tileDefinitionManager[change.NewTile.TypeId];

                    //TODO: this is firing AFTER a tile is destroyed, resetting the health of tiles that get exploded in ExplosionSystem.Processing
                    // it only fires ONCE cause the event is fired only after the loop there is done, but this means that if you, for example
                    // have a 200 hp tile -> 100 hp plating -> 25 hp lattice
                    // dealing 230 hp damage to it will leave you with a 100 hp plating.
                    // but dealing 310 hp damage to it will leave you with a 25 hp lattice.
                    // this is an edge case nightmare that im ghonna fix later
                    // but tiles are so easy to break that this wont matter 99% of the time
                    SetTileHealth(gridHealth, indices, tileDefCase2.TileMaxHealth); //TODO: fix tile health
                    break;
            }
        }
    }

    /// <summary>
    /// copied from mono's SharedShipRepairSystem. Returns the indices of the chunk that contains the specified gridIndices.
    /// </summary>
    /// <param name="gridIndices"></param>
    /// <param name="chunkSize"></param>
    /// <returns></returns>
    private Vector2i GetTileHealthChunkIndices(Vector2i gridIndices, int chunkSize)
    {
        var xCoord = gridIndices.X < 0 ? 1 - chunkSize + gridIndices.X : gridIndices.X;
        var yCoord = gridIndices.Y < 0 ? 1 - chunkSize + gridIndices.Y : gridIndices.Y;
        var x = xCoord / chunkSize;
        var y = yCoord / chunkSize;
        return new Vector2i(x, y);
    }

    /// <summary>
    /// copied from mono's SharedShipRepairSystem. Returns the chunk-specific indices of these gridIndices.
    /// </summary>
    private Vector2i GetRelativeIndices(Vector2i gridIndices, int chunkSize)
    {
        var x = MathHelper.Mod(gridIndices.X, chunkSize);
        var y = MathHelper.Mod(gridIndices.Y, chunkSize);
        return new Vector2i(x, y);
    }

    /// <summary>
    /// copied from mono's SharedShipRepairSystem. Gets OR creates & gets the chunk in the gridIndices of the GridTileHealthComp data.
    /// </summary>
    private TileHealthChunk GetCreateChunk(GridTileHealthComponent data, Vector2i gridIndices)
    {
        var chunkSize = data.ChunkSize;
        var chunkIndices = GetTileHealthChunkIndices(gridIndices, chunkSize);

        if (!data.Chunks.TryGetValue(chunkIndices, out var chunk))
        {
            chunk = new TileHealthChunk
            {
                TileHealths = new int[chunkSize * chunkSize]
            };
            Array.Fill<int>(chunk.TileHealths, EmptyTileHealth);
            data.Chunks[chunkIndices] = chunk;
        }
        return chunk;
    }
    /// <summary>
    /// copied from mono's SharedShipRepairSystem. Returns the chunk located at the specified gridIndices, inside data.
    /// </summary>
    private bool TryGetChunk(GridTileHealthComponent data, Vector2i gridIndices, [NotNullWhen(true)] out TileHealthChunk? chunk)
    {
        var chunkSize = data.ChunkSize;
        var chunkIndices = GetTileHealthChunkIndices(gridIndices, chunkSize);
        return data.Chunks.TryGetValue(chunkIndices, out chunk);
    }

    /// <summary>
    /// Modify tile HP by the specified amount. Negative = repair, positive = damage.
    /// </summary>
    public void ModifyTileHealth(GridTileHealthComponent gridHealthComp, Vector2i indices, int damage)
    {
        var chunkSize = gridHealthComp.ChunkSize;
        var relevantChunk = GetCreateChunk(gridHealthComp, indices);
        var relativeIndices = GetRelativeIndices(indices, chunkSize);
        relevantChunk.TileHealths[relativeIndices.X + relativeIndices.Y * chunkSize] -= damage;
    }
    /// <summary>
    /// Set the tile HP to this exact amount.
    /// </summary>
    public void SetTileHealth(GridTileHealthComponent gridHealthComp, Vector2i indices, int newHealth)
    {
        var chunkSize = gridHealthComp.ChunkSize;
        var relevantChunk = GetCreateChunk(gridHealthComp, indices);
        var relativeIndices = GetRelativeIndices(indices, chunkSize);
        relevantChunk.TileHealths[relativeIndices.X + relativeIndices.Y * chunkSize] = newHealth;
    }
    /// <summary>
    /// Returns the health of the tile at indices.
    /// </summary>
    public int GetTileHealth(GridTileHealthComponent gridHealthComp, Vector2i indices)
    {
        var chunkSize = gridHealthComp.ChunkSize;
        var relevantChunk = GetCreateChunk(gridHealthComp, indices);
        var relativeIndices = GetRelativeIndices(indices, chunkSize);
        return relevantChunk.TileHealths[relativeIndices.X + relativeIndices.Y * chunkSize];
    }
}
