namespace Content.Server._Carmine.TileHealth;

/// <summary>
/// Component that stores the health value of one SINGLE tile, stored per-grid as part of <see cref="GridTileHealthComponent"/>.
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
    /// Creates a new TileHealth.
    /// </summary>
    /// <param name="gridIndex">The grid entity this tile belongs to.</param>
    /// <param name="gridIndices">>The grid indices of this tile.</param>
    /// <param name="health">The health of this tile.</param>
    public TileHealth(EntityUid gridIndex, Vector2i gridIndices, int health = 100)
    {
        GridIndex = gridIndex;
        GridIndices = gridIndices;
        Health = health;
    }

    /// <summary>
    /// Creates a copy of another TileHealth.
    /// </summary>
    /// <param name="other">The TileHealth to copy.</param>
    public TileHealth(TileHealth other)
    {
        GridIndex = other.GridIndex;
        GridIndices = other.GridIndices;
        Health = other.Health;
    }

    /// <summary>
    /// Creates a new empty TileHealth.
    /// </summary>
    public TileHealth()
    {
    }
}
