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

        [ViewVariables]
        //[IncludeDataField(customTypeSerializer:typeof(TileAtmosCollectionSerializer))]
        public Dictionary<Vector2i, TileHealth> Tiles = new(1000);

        [ViewVariables]
        public HashSet<TileHealth> MapTiles = new(1000);
    }
}
