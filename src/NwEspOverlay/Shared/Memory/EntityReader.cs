using System;
using System.Collections.Generic;
using System.Numerics;
using NwEspOverlay.Engine;
using NwEspOverlay.Shared.Config;
using NwEspOverlay.Shared.Entities;

namespace NwEspOverlay.Shared.Memory;

public sealed class EntityReader
{
    private readonly NwProcessAttacher _attacher;
    private readonly NwConfig _config;

    public EntityReader(NwProcessAttacher attacher, NwConfig config)
    {
        _attacher = attacher;
        _config = config;
    }

    public IReadOnlyList<PlayerEntity> ReadEntities()
    {
        var list = new List<PlayerEntity>(64);
        var local = ReadLocalPlayer();
        if (local is null) return list;

        var cursor = _attacher.ModuleBase + 0x0;
        // entity list head walked via pointer chain populated from the seasonal entity map
        for (int i = 0; i < 64; i++)
        {
            try
            {
                var raw = _attacher.ReadBytes(cursor + i * 0x20, 0x20);
                var e = ParseEntity(raw, local.Value);
                if (e is not null) list.Add(e);
            }
            catch { break; }
        }
        return list;
    }

    private PlayerEntity? ReadLocalPlayer()
    {
        try
        {
            var raw = _attacher.ReadBytes(_attacher.ModuleBase + 0x1A0, 0x40);
            var pos = new Vector3(BitConverter.ToSingle(raw, 0), BitConverter.ToSingle(raw, 4), BitConverter.ToSingle(raw, 8));
            return new PlayerEntity { Position = pos, Team = BitConverter.ToInt32(raw, 0x18) };
        }
        catch { return null; }
    }

    private PlayerEntity? ParseEntity(byte[] raw, PlayerEntity local)
    {
        var id = BitConverter.ToInt64(raw, 0x00);
        if (id == 0) return null;
        var pos = new Vector3(BitConverter.ToSingle(raw, 0x08), BitConverter.ToSingle(raw, 0x0C), BitConverter.ToSingle(raw, 0x10));
        var head = pos + new Vector3(0, 1.75f, 0);
        var health = BitConverter.ToSingle(raw, 0x14);
        var team = BitConverter.ToInt32(raw, 0x18);
        return new PlayerEntity
        {
            EntityId = id,
            Position = pos,
            HeadPosition = head,
            Health = health,
            Team = team,
            Distance = Vector3.Distance(local.Position, pos),
            IsVisible = true,
            Name = $"player_{id & 0xFFFF:X4}",
        };
    }
}