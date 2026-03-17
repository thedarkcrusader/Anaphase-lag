using System.Numerics;
using Content.Shared._ES.Camera;
using Content.Shared.Camera;
using Content.Shared.CCVar;
using Robust.Shared.Configuration;

namespace Content.Client.Camera;

public sealed class CameraRecoilSystem : SharedCameraRecoilSystem
{
    [Dependency] private readonly IConfigurationManager _configManager = default!;

    public float _intensity; //CARMINE private -> public

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<CameraKickEvent>(OnCameraKick);

        Subs.CVar(_configManager, CCVars.ScreenShakeIntensity, OnCvarChanged, true);
    }

    private void OnCvarChanged(float value)
    {
        _intensity = value;
        cameraRecoilIntensity = value; //CARMINE - fix ES screenshake not affecting rotation
    }

    private void OnCameraKick(CameraKickEvent ev)
    {
        KickCamera(GetEntity(ev.NetEntity), ev.Recoil);
    }

    public override void KickCamera(EntityUid uid, Vector2 recoil, CameraRecoilComponent? component = null)
    {
        if (_intensity == 0)
            return;

        if (!Resolve(uid, ref component, false))
            return;

        recoil *= _intensity * ESScreenshakeSystem.SCREENSHAKE_OFFSET_MULTIPLIER;

        // Use really bad math to "dampen" kicks when we're already kicked.
        var existing = component.CurrentKick.Length();
        var dampen = existing / ESScreenshakeSystem.SCREENSHAKE_OFFSET_MAX;
        component.CurrentKick += recoil * (1 - dampen);

        if (component.CurrentKick.Length() > ESScreenshakeSystem.SCREENSHAKE_OFFSET_MAX)
            component.CurrentKick = component.CurrentKick.Normalized() * ESScreenshakeSystem.SCREENSHAKE_OFFSET_MAX;

        component.LastKickTime = 0;
    }
}
