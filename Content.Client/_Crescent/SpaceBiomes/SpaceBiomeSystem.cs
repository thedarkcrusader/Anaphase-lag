using Content.Shared._Crescent.SpaceBiomes;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Client.Player;
using Robust.Client.GameObjects;
using Content.Shared.Shuttles.Components;
using Content.Client.Salvage;
using System.Numerics;
using Content.Client.EarcutNet;
using System.Linq;
using Robust.Shared.Toolshed.TypeParsers;

namespace Content.Client._Crescent.SpaceBiomes;

public sealed class SpaceBiomeSystem : EntitySystem
{
    [Dependency] private readonly IPlayerManager _playerMan = default!;
    [Dependency] private readonly IPrototypeManager _protMan = default!;
    [Dependency] private readonly TransformSystem _formSys = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IEntityManager _entMan = default!;

    private float _updTimer;
    private const float UpdateInterval = 0.5f; // in seconds - how often the checks for this system run

    private ProtoId<SpaceBiomePrototype>? _cachedBiomeProto;
    private EntityUid? _cachedGrid;
    private EntityUid? _cachedMap;
    // CARMINE: for biome vertexes, cache the result of the earcut triangulation calculation in this so we don't do it per-frame. vertex data dont change midgame
    // string = biomeID
    // flatCoords -> flattened coordinates obtained from the biome's vertex coordinate vector2 YAML
    // triangles -> indices of triangles in flatCoords, obtained from Earcut.Tesselate.
    Dictionary<string, (float[] flatCoords, List<int> triangles)> _biomeTriangulationCache = new();


    public override void Initialize()
    {
        base.Initialize();
        //carmine edit - we dont have these enabled right now so i'm ghonna leave em commented until we do, cuz we might never have ftl or salvage
        // SubscribeLocalEvent<FTLMapComponent, SpaceBiomeMapChangeMessage>(OnFTLMapChanged);
        // SubscribeLocalEvent<SalvageExpeditionComponent, SpaceBiomeMapChangeMessage>(OnSalvageMapChanged);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (!_timing.IsFirstTimePredicted) //otherwise this will tick like 5x faster on client. thanks prediction
            return;
        //update timers
        _updTimer += frameTime;
        if (_updTimer < UpdateInterval)
            return;
        _updTimer -= UpdateInterval;

        // 0. grab the local player ent
        if (_playerMan.LocalEntity == null) //this should never be null i thinky
            return;

        var localPlayerUid = _playerMan.LocalEntity.Value;
        var xform = Transform(localPlayerUid);
        //var ourCoord = xform.Coordinates; //HAHA THIS IS ACTUALLY GRID COORDS (RELATIVE TO PARENT), NOT WORLD COORDS!! FOR BIOME PROCESSING!!!! FUCK!!!!!!!
        var ourCoord = _formSys.GetWorldPosition(xform);
        // 1. grab the local grid, if any. if not, send msg signalling we entered space
        var newGrid = xform.GridUid;

        if (newGrid != _cachedGrid) //if true, we have changed grids since last update
        {
            _cachedGrid = newGrid;
            var message = new PlayerParentChangedMessage(newGrid); //if this is null it notifies that we're in space
            RaiseLocalEvent(localPlayerUid, ref message, true);

        }
        // 2. query all spacebiomes present & check if we are PointInPolygon for that biome's vertexes
        var biomeProtos = _protMan.EnumeratePrototypes<SpaceBiomePrototype>();
        ProtoId<SpaceBiomePrototype>? newBiomeProto = null;
        foreach (var biome in biomeProtos)
        {
            if (biome.VertexCoordinates.Count == 0) //if the biome has no coords then we don't bother doing anything
                continue;
            var flattenedCoords = new float[biome.VertexCoordinates.Count * 2];
            var tesselationResult = new List<int>();
            // Get triangle indices from earcut
            // in ShuttleMapControl.xaml.cs we cache the triangulation result, because the actual coordinates we want
            // are UI coordinates and those need to be live calculated (cuz transform + scalePosition)
            // we also cache flattenedCoords, even if it's not much to calculate we might as well
            if (!_biomeTriangulationCache.TryGetValue(biome.ID, out var cached)) //if we haven't previously calculated flattenedCoords & tesselation result, do it & cache
            {
                int i = 0;
                foreach (var coordPair in biome.VertexCoordinates)
                {
                    // Flatten markers into the [x0,y0, x1,y1, ...] format earcut expects
                    flattenedCoords[i * 2] = coordPair.X;
                    flattenedCoords[i * 2 + 1] = coordPair.Y;
                    i++;
                }
                tesselationResult = Earcut.Tessellate(flattenedCoords.Select(f => (double)f).ToList(), []);
                _biomeTriangulationCache[biome.ID] = (flattenedCoords, tesselationResult);  //tesselationResult: this is in format like [ 1 0 2 2 2 4 1 2 3 ]
                                                                                            //that is the indices of the POINTS forming a triangle. 1 0 2 | 0 2 3 | 1 2 3 being
                                                                                            //3 triangles.
                                                                                            // 1st 0nd 2nd points - triangle 1
                                                                                            // 0nd 2nd 3rd points - triangle 2
                                                                                            // 1st 2nd 3rd points - triangle 3
                                                                                            // this example isnt a valid triangle set but you get the idea
            }
            else
            {
                flattenedCoords = cached.flatCoords;
                tesselationResult = cached.triangles;
            }
            // from the top info, convert indices back to a list of coordinates / vertices that TriangleList wants + do the matrix stuff to it
            var triangleVerts = new Vector2[tesselationResult.Count];
            for (int j = 0; j < tesselationResult.Count; j++)
            {
                int idx = tesselationResult[j];
                triangleVerts[j] = new Vector2(flattenedCoords[idx * 2], flattenedCoords[idx * 2 + 1]);
            }
            if (PointInPolygon(new Vector2(ourCoord.X, ourCoord.Y), triangleVerts.ToList()))
            {
                newBiomeProto = biome.ID;
            }
        }
        // SpaceBiomeSourceComponent? newSource = null;
        // var query = EntityQueryEnumerator<SpaceBiomeSourceComponent>();
        // while (query.MoveNext(out var sourceUid, out var comp))
        // {
        //     var otherCoord = Transform(sourceUid).Coordinates;
        //     if (!ourCoord.TryDistance(EntityManager, otherCoord, out var distance) || distance > (comp.SwapDistance ?? float.MaxValue)) //we're too far from this source, move on
        //         continue;

        //     if (newSource == null || //this whole shebang picks the highest priority source from the EQE
        //             comp.Priority > newSource.Priority ||
        //             comp.Priority == newSource.Priority && comp == _cachedSource)
        //     {
        //         newSource = comp;
        //     }
        // }
        // 3. check the mapid and check if its different than the cached mapid from the last update
        EntityUid? newMap = _formSys.GetMap(localPlayerUid);
        // 4. this is the actual checking bit
        // if the map changed then it cant be the same source from last update, so we do _cachedSource = newSource anyway.
        if (_cachedMap != newMap || _cachedBiomeProto != newBiomeProto)
        {
            var mapSwapMsg = new SpaceBiomeMapChangeMessage();
            if (newMap != null) //if the new map is null then :godo: we are borked anyway
            {
                RaiseLocalEvent((EntityUid)newMap, ref mapSwapMsg, true);
            }
            _cachedMap = newMap;
            _cachedBiomeProto = newBiomeProto;
            SpaceBiomePrototype biome;
            if (mapSwapMsg.Biome != null)
                biome = _protMan.Index<SpaceBiomePrototype>(mapSwapMsg.Biome);
            else
                biome = _protMan.Index<SpaceBiomePrototype>(newBiomeProto ?? "BiomeDefault");
            //note: this is where the parallax should swap. eventually.
            var biomeSwapMsg = new SpaceBiomeSwapMessage(biome);
            RaiseLocalEvent(localPlayerUid, ref biomeSwapMsg, true);

        }
    }

    //taken from https://www.geeksforgeeks.org/dsa/how-to-check-if-a-given-point-lies-inside-a-polygon/
    // this algorithm checks if your point is inside the listed polygon
    // it does this by effectively checking "does it fit within the Y range of the polygon"
    // if so, then take our point and draw an infinitely long line to the right.
    // if our point passes a polygon's EDGE, then flip the "are we inside" boolean
    // go to that link and itll make alot more sense.
    private bool PointInPolygon(Vector2 point, List<Vector2> polygon)
    {
        int numVertices = polygon.Count;
        double x = point.X, y = point.Y;
        bool inside = false;

        // Store the first Vector2 in the polygon and initialize the second Vector2
        Vector2 p1 = polygon[0], p2;

        // Loop through each edge in the polygon
        for (int i = 1; i <= numVertices; i++)
        {
            // Get the next Vector2 in the polygon
            p2 = polygon[i % numVertices];

            // Check if the Vector2 is above the minimum y coordinate of the edge
            if (y > Math.Min(p1.Y, p2.Y))
            {
                // Check if the Vector2 is below the maximum y coordinate of the edge
                if (y <= Math.Max(p1.Y, p2.Y))
                {
                    // Check if the Vector2 is to the left of the maximum x coordinate of the edge
                    if (x <= Math.Max(p1.X, p2.X))
                    {
                        // Calculate the x-intersection of the line connecting the Vector2 to the edge
                        double xIntersection = (y - p1.Y) * (p2.X - p1.X) / (p2.Y - p1.Y) + p1.X;

                        // Check if the Vector2 is on the same line as the edge or to the left of the x-intersection
                        if (p1.X == p2.X || x <= xIntersection)
                        {
                            // Flip the inside flag
                            inside = !inside;
                        }
                    }
                }
            }

            // Store the current Vector2 as the first Vector2 for the next iteration
            p1 = p2;
        }

        // Return the value of the inside flag
        return inside;
    }

    //carmine edit - we dont have these enabled right now so i'm ghonna leave em commented until we do, cuz we might never have ftl or salvage
    // private void OnFTLMapChanged(Entity<FTLMapComponent> ent, ref SpaceBiomeMapChangeMessage args)
    // {
    //     args.Biome = ent.Comp.Biome;
    // }

    // private void OnSalvageMapChanged(Entity<SalvageExpeditionComponent> ent, ref SpaceBiomeMapChangeMessage args)
    // {
    //     args.Biome = ent.Comp.Biome;
    // }
}
