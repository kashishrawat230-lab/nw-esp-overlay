using System.IO;
using Newtonsoft.Json;

namespace NwEspOverlay.Shared.Config;

public sealed class NwConfig
{
    public string GameProcessName { get; set; } = "NewWorld";
    public string IpcPipeName { get; set; } = "nw-esp-overlay-ipc";
    public string EntityMapPath { get; set; } = "maps/nw-2026-entitymap.json";

    public int ScreenWidth { get; set; } = 2560;
    public int ScreenHeight { get; set; } = 1440;
    public int TickIntervalMs { get; set; } = 16;

    public int LocalTeam { get; set; } = 0;
    public bool TeamFilter { get; set; } = true;
    public float MaxEspDistance { get; set; } = 250f;
    public float FovRadians { get; set; } = 1.2217f;
    public float[] ViewMatrix { get; set; } = new float[16];

    public bool AimbotEnabled { get; set; } = false;
    public bool AimbotVisibleOnly { get; set; } = true;
    public float AimbotFovPixels { get; set; } = 180f;
    public float AimbotSmoothing { get; set; } = 6f;

    public float RadarMaxDistance { get; set; } = 150f;

    public static NwConfig LoadOrDefault(string path)
    {
        if (!File.Exists(path)) return new NwConfig();
        try
        {
            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<NwConfig>(json) ?? new NwConfig();
        }
        catch { return new NwConfig(); }
    }
}