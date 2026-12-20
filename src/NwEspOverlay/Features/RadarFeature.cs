using System.Collections.Generic;
using NwEspOverlay.Shared.Config;
using NwEspOverlay.Shared.Overlay;

namespace NwEspOverlay.Features;

public sealed class RadarFeature
{
    private readonly NwConfig _config;
    private readonly List<RadarBlip> _blips = new();

    public IReadOnlyList<RadarBlip> Blips => _blips;

    public RadarFeature(NwConfig config) => _config = config;

    public void Update(EspSnapshot snapshot)
    {
        _blips.Clear();
        foreach (var box in snapshot.Boxes)
        {
            if (box.Distance > _config.RadarMaxDistance) continue;
            _blips.Add(new RadarBlip
            {
                X = box.Screen.X - _config.ScreenWidth / 2f,
                Y = box.Screen.Y - _config.ScreenHeight / 2f,
                Distance = box.Distance,
                Team = box.Team,
            });
        }
    }
}