using System.Collections.Generic;
using System.Numerics;
using NwEspOverlay.Engine;
using NwEspOverlay.Shared.Config;
using NwEspOverlay.Shared.Entities;
using NwEspOverlay.Shared.Overlay;

namespace NwEspOverlay.Features;

public sealed class AimbotFeature
{
    private readonly NwProcessAttacher _attacher;
    private readonly NwConfig _config;
    private PlayerEntity? _target;

    public AimbotFeature(NwProcessAttacher attacher, NwConfig config)
    {
        _attacher = attacher;
        _config = config;
    }

    public void Tick(IReadOnlyList<PlayerEntity> entities, EspSnapshot snapshot)
    {
        if (!_config.AimbotEnabled) return;

        var center = new Vector2(_config.ScreenWidth / 2f, _config.ScreenHeight / 2f);
        PlayerEntity? best = null;
        float bestScore = float.MaxValue;

        foreach (var e in entities)
        {
            if (e.Health <= 0) continue;
            if (_config.TeamFilter && e.Team == _config.LocalTeam) continue;
            if (_config.AimbotVisibleOnly && !e.IsVisible) continue;

            var box = snapshot.FindClosest(e.Name);
            if (box is null) continue;

            var delta = Vector2.Distance(box.Screen, center);
            if (delta > _config.AimbotFovPixels) continue;

            var score = delta + e.Distance * 0.05f;
            if (score < bestScore) { bestScore = score; best = e; }
        }

        _target = best;
        if (_target is null) return;

        var targetBox = snapshot.FindClosest(_target.Name);
        if (targetBox is null) return;

        var aimDelta = targetBox.Screen - center;
        var smoothing = System.Math.Max(1f, _config.AimbotSmoothing);
        var step = aimDelta / smoothing;
        WriteMouseDelta((int)step.X, (int)step.Y);
    }

    private void WriteMouseDelta(int dx, int dy)
    {
        if (dx == 0 && dy == 0) return;
        NativeInput.SendRelativeMouse(dx, dy);
    }
}