using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace NwEspOverlay.Shared.Overlay;

public sealed class EspSnapshot
{
    public IReadOnlyList<EspBox> Boxes { get; init; } = new List<EspBox>();

    public EspBox? FindClosest(string name) =>
        Boxes.Where(b => b.Name == name).OrderBy(b => b.Distance).FirstOrDefault();
}

public sealed class EspBox
{
    public Vector2 Screen { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Health { get; set; }
    public float Distance { get; set; }
    public int Team { get; set; }
    public bool IsVisible { get; set; }
}

public sealed class RadarBlip
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Distance { get; set; }
    public int Team { get; set; }
}