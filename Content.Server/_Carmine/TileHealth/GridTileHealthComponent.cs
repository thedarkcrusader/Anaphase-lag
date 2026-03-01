namespace Content.Server._Carmine.TileHealth
{
    /// <summary>
    ///     Component used to store the HP of all tiles contained in a grid.
    ///     CARMINE TODO: move all of this to a chunk-based storage for better performance. Check mono's ShipRepairSystem for an example how, thanks Ilya!
    /// </summary>
    [RegisterComponent, Serializable]
    public sealed partial class GridTileHealthComponent : Component
    {
        /// <summary>
        /// N to use for the NxN chunks.
        /// </summary>
        [DataField, AutoNetworkedField]
        public int ChunkSize = 5;

        /// <summary>
        /// This stores the health of each tile on a specific grid as a dict of TileHealths. The TileHealth itself actually has the health of that tile.
        /// </summary>
        [ViewVariables]
        public Dictionary<Vector2i, TileHealthChunk> Chunks = new();
    }

    [DataDefinition, Serializable]
    public sealed partial class TileHealthChunk
    {
        /// <summary>
        /// Flattened array of tiles for this chunk. Access via x + y * size.
        /// </summary>
        [DataField]
        public int[] TileHealths = default!;

        [DataField]
        public int NextUid = 0;
    }
}


