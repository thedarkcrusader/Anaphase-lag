using Content.Shared._Carmine.TileHealth; //carmine
using Content.Shared.Database;
using Content.Shared.Fluids.Components;
using Content.Shared.Interaction;
using Content.Shared.Maps;
using Content.Shared.Physics;
using Content.Shared.Popups; //carmine
using Content.Shared.Tools.Components;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Shared.Tools.Systems;

public abstract partial class SharedToolSystem
{
    [Dependency] private readonly INetManager _net = default!;
    [Dependency] private readonly SharedTileHealthSystem _shTiHeSy = default!; //CARMINE

    public void InitializeTile()
    {
        SubscribeLocalEvent<ToolTileCompatibleComponent, AfterInteractEvent>(OnToolTileAfterInteract);
        SubscribeLocalEvent<ToolTileCompatibleComponent, TileToolDoAfterEvent>(OnToolTileComplete);
    }

    private void OnToolTileAfterInteract(Entity<ToolTileCompatibleComponent> ent, ref AfterInteractEvent args)
    {
        if (args.Handled || args.Target != null && !HasComp<PuddleComponent>(args.Target))
            return;

        args.Handled = UseToolOnTile((ent, ent, null), args.User, args.ClickLocation);
    }

    private void OnToolTileComplete(Entity<ToolTileCompatibleComponent> ent, ref TileToolDoAfterEvent args)
    {
        Logger.Info("ON TOOL TILE COMPLETE");
        var comp = ent.Comp;
        if (args.Handled || args.Cancelled)
            return;

        if (!TryComp<ToolComponent>(ent, out var tool))
            return;

        var gridUid = GetEntity(args.Grid);
        if (!TryComp<MapGridComponent>(gridUid, out var grid))
        {
            Log.Error("Attempted use tool on a non-existent grid?");
            return;
        }

        var tileRef = _maps.GetTileRef(gridUid, grid, args.GridTile);
        var coords = _maps.ToCoordinates(tileRef, grid);
        if (comp.RequiresUnobstructed && _turfs.IsTileBlocked(gridUid, tileRef.GridIndices, CollisionGroup.MobMask))
            return;

        if (args.AreWeRepairing)
        {
            //_popup.PopupClient(Loc.GetString("welder-repair-tile-repair-success"), args.User, args.User); //i have no idea why this doesn't work. this is how SharedToolSystem.Welder does it.
            _popup.PopupPredicted(Loc.GetString("welder-repair-tile-repair-success"), args.User, null);
            if (!TryRepairWithToolQualities(tileRef, tool.Qualities))
                return;
        }
        else
        {
            if (!TryDeconstructWithToolQualities(tileRef, tool.Qualities))
                return;
        }

        AdminLogger.Add(
            LogType.LatticeCut,
            LogImpact.Medium,
            $"{ToPrettyString(args.User):player} used {ToPrettyString(ent)} to edit the tile at {coords}");
        args.Handled = true;
    }

    private bool UseToolOnTile(Entity<ToolTileCompatibleComponent?, ToolComponent?> ent, EntityUid user, EntityCoordinates clickLocation)
    {
        Logger.Info("USE TOOL ON TILE RUNNING AT START");
        if (!Resolve(ent, ref ent.Comp1, ref ent.Comp2, false))
            return false;

        var comp = ent.Comp1!;
        var tool = ent.Comp2!;
        var areWeRepairing = false; //CARMINE: decides wether, on this interaction, we are trying to fix tile HP, or deconstruct tile to its baseturf

        if (!_mapManager.TryFindGridAt(_transformSystem.ToMapCoordinates(clickLocation), out var gridUid, out var mapGrid))
            return false;

        var tileRef = _maps.GetTileRef(gridUid, mapGrid, clickLocation);
        var tileDef = (ContentTileDefinition) _tileDefManager[tileRef.Tile.TypeId];

        //CARMINE: are we repairing a tile or deconstructing it?
        if (tool.Qualities.ContainsAny(tileDef.RepairTools))
            areWeRepairing = true;
        else if (!tool.Qualities.ContainsAny(tileDef.DeconstructTools)) //CARMINE: only bother checking this if we aren't repairing
            return false;

        if (string.IsNullOrWhiteSpace(tileDef.BaseTurf))
            return false;

        if (comp.RequiresUnobstructed && _turfs.IsTileBlocked(gridUid, tileRef.GridIndices, CollisionGroup.MobMask))
            return false;

        var coordinates = _maps.GridTileToLocal(gridUid, mapGrid, tileRef.GridIndices);
        if (!InteractionSystem.InRangeUnobstructed(user, coordinates, popup: false))
            return false;

        var args = new TileToolDoAfterEvent(GetNetEntity(gridUid), tileRef.GridIndices, areWeRepairing);
        if (areWeRepairing)
        {
            //this is a bit more heavyweight than deconstructing, so:
            Logger.Info("ATTEMPTING REPAIR");
            // 1. check/grab gridtilehealthcomp. we do this here cuz we dont need to grab it if we aren't repairing
            if (!TryComp<GridTileHealthComponent>(gridUid, out var gridHealth))
                return false;
            // 2. if the tile health is >= tileproto's max health, then no need to repair & inform player.
            if (_shTiHeSy.GetTileHealth(gridHealth, tileRef.GridIndices) >= tileDef.TileMaxHealth)
            {
                Logger.Info("TILE FULL HEALTH");
                //_popup.PopupClient(Loc.GetString("welder-repair-tile-full-health"), ent, user); //i have no idea why this doesn't work. this is how SharedToolSystem.Welder does it.
                _popup.PopupPredicted(Loc.GetString("welder-repair-tile-full-health"), user, null); //this shows it to everyone. when u figure out how popupclient works, use that instead
                return false;
            }
        }
        UseTool(ent, user, ent, comp.Delay, tool.Qualities, args, out _, toolComponent: tool);
        return true;
    }

    public bool TryDeconstructWithToolQualities(TileRef tileRef, PrototypeFlags<ToolQualityPrototype> withToolQualities)
    {
        Logger.Info("TRY DECONSTRUCT WITH TOOL QUALITIES RUNNING");
        var tileDef = (ContentTileDefinition) _tileDefManager[tileRef.Tile.TypeId];
        if (withToolQualities.ContainsAny(tileDef.DeconstructTools))
        {
            // don't do this on the client or else the tile entity spawn mispredicts and looks horrible
            return _net.IsClient || _tiles.DeconstructTile(tileRef);
        }
        return false;
    }

    public bool TryRepairWithToolQualities(TileRef tileRef, PrototypeFlags<ToolQualityPrototype> withToolQualities)
    {
        Logger.Info("TRY REPAIR WITH TOOL QUALITIES RUNNING");
        var tileDef = (ContentTileDefinition) _tileDefManager[tileRef.Tile.TypeId];
        if (withToolQualities.ContainsAny(tileDef.RepairTools))
        {
            Logger.Info("SHOULD SHOW tile repaired! now");
            // don't do this on the client or else the tile entity spawn mispredicts and looks horrible
            return _net.IsClient || _shTiHeSy.RepairTile(tileRef);
        }
        return false;
    }
}
