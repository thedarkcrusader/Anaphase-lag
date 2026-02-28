using System.Collections.Concurrent;
using Content.Server._Carmine.TileHealth;
using Content.Server.Atmos.EntitySystems;
using Content.Server.Atmos.Piping.Components;
using Content.Server.Atmos.Serialization;
using Content.Server.NodeContainer.NodeGroups;
using Content.Shared.Atmos.Components;

namespace Content.Server._Carmine.TileHealth
{
    /// <summary>
    ///     Component used to store the HP of all tiles contained in a grid.
    /// </summary>
    [RegisterComponent, Serializable]
    public sealed partial class GridTileHealthComponent : Component
    {

        /// <summary>
        /// This stores the health of each tile on a specific grid as a dict of TileHealths. The TileHealth itself actually has the health of that tile.
        /// </summary>
        [ViewVariables]
        //[IncludeDataField(customTypeSerializer:typeof(TileAtmosCollectionSerializer))]
        public Dictionary<Vector2i, TileHealth> Tiles = new(1000); //1000 was what atmos used so its probs ok as a base
    }
}
