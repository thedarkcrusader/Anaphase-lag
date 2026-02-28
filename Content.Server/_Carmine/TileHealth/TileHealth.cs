namespace Content.Server._Carmine.TileHealth;

/// <summary>
/// Component that stores the health value of one SINGLE tile.
/// </summary>
public sealed class TileHealth
{
    /// <summary>
    /// The last cycle this tile's air was archived into <see cref="AirArchived"/>.
    /// See <see cref="AirArchived"/> for more info on archival.
    /// </summary>
    [ViewVariables]
    public int Health = 100;
    /// <summary>
    /// Grid entity this tile belongs to.
    /// </summary>
    [ViewVariables]
    public EntityUid GridIndex;

    /// <summary>
    /// The grid indices of this tile.
    /// </summary>
    [ViewVariables]
    public Vector2i GridIndices;

    /// <summary>
    /// If true, this tile does not actually exist on the grid, it only exists to represent the map's atmosphere for
    /// adjacent grid tiles.
    /// This tile often has immutable air and is sitting off the edge of the grid, where there is no grid.
    /// </summary>
    [ViewVariables]
    public bool NoGridTile;

    /// <summary>
    /// Creates a new TileAtmosphere.
    /// </summary>
    /// <param name="gridIndex">The grid entity this tile belongs to.</param>
    /// <param name="gridIndices">>The grid indices of this tile.</param>
    /// <param name="mixture">The gas mixture of this tile.</param>
    /// <param name="immutable">If true, the gas mixture will be marked immutable.</param>
    /// <param name="space">If true, this tile is considered space.</param>
    public TileHealth(EntityUid gridIndex, Vector2i gridIndices, int health = 100)
    {
        GridIndex = gridIndex;
        GridIndices = gridIndices;
        Health = health;
    }

    /// <summary>
    /// Creates a copy of another TileAtmosphere.
    /// </summary>
    /// <param name="other">The TileAtmosphere to copy.</param>
    public TileHealth(TileHealth other)
    {
        GridIndex = other.GridIndex;
        GridIndices = other.GridIndices;
        Health = other.Health;
        NoGridTile = other.NoGridTile;
    }

    /// <summary>
    /// Creates a new empty TileAtmosphere.
    /// </summary>
    public TileHealth()
    {
    }
}
