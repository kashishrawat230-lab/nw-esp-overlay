using System.Collections.Generic;
using System.Numerics;
using NwEspOverlay.Shared.Config;
using NwEspOverlay.Shared.Entities;
using NwEspOverlay.Shared.Overlay;

namespace NwEspOverlay.Features;

public sealed class EspFeature
{
    private readonly NwConfig _config;

    public EspFeature(NwConfig config) => _config = config;

    public EspSnapshot Build(IReadOnlyList<PlayerEntity> entities)
    {
        var boxes = new List<EspBox>(entities.Count);
        foreach (var e in entities)
        {
            if (e.Health <= 0) continue;
            if (e.Distance > _config.MaxEspDistance) continue;
            if (_config.TeamFilter && e.Team == _config.LocalTeam) continue;

            var screen = WorldToScreen(e.Position, _config.ViewMatrix, _config.ScreenWidth, _config.ScreenHeight);
            if (screen is null) continue;

            var height = e.HeadPosition.Y - e.Position.Y;
            var boxHeight = (float)(_config.ScreenHeight / (2.0 * e.Distance * (float)System.Math.Tan(_config.FovRadians / 2.0)) * height);
            var boxWidth = boxHeight * 0.6f;

            boxes.Add(new EspBox
            {
                Screen = screen.Value,
                Width = boxWidth,
                Height = boxHeight,
                Name = e.Name,
                Health = e.Health,
                Distance = e.Distance,
                Team = e.Team,
                IsVisible = e.IsVisible,
            });
        }
        return new EspSnapshot { Boxes = boxes };
    }

    private static Vector2? WorldToScreen(Vector3 world, float[] view, int sw, int sh)
    {
        var clipX = world.X * view[0] + world.Y * view[4] + world.Z * view[8] + view[12];
        var clipY = world.X * view[1] + world.Y * view[5] + world.Z * view[9] + view[13];
        var clipW = world.X * view[3] + world.Y * view[7] + world.Z * view[11] + view[15];
        if (clipW < 0.1f) return null;
        var ndcX = clipX / clipW;
        var ndcY = clipY / clipW;
        return new Vector2((ndcX + 1f) * 0.5f * sw, (1f - ndcY) * 0.5f * sh);
    }
}