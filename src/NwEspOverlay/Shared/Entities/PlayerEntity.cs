using System.Numerics;

namespace NwEspOverlay.Shared.Entities;

public sealed class PlayerEntity
{
    public string Name { get; set; } = string.Empty;
    public Vector3 Position { get; set; }
    public Vector3 HeadPosition { get; set; }
    public float Health { get; set; }
    public float Distance { get; set; }
    public int Team { get; set; }
    public bool IsVisible { get; set; }
    public long EntityId { get; set; }
}