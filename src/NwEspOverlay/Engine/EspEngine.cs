using System;
using System.Threading;
using System.Threading.Tasks;
using NwEspOverlay.Features;
using NwEspOverlay.Shared.Config;
using NwEspOverlay.Shared.Memory;

namespace NwEspOverlay.Engine;

public sealed class EspEngine : IDisposable
{
    private readonly NwProcessAttacher _attacher;
    private readonly NwConfig _config;
    private readonly EntityReader _entityReader;
    private readonly EspFeature _esp;
    private readonly AimbotFeature _aimbot;
    private readonly RadarFeature _radar;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    public event Action<EspSnapshot>? SnapshotUpdated;

    public EspEngine(NwProcessAttacher attacher, NwConfig config)
    {
        _attacher = attacher;
        _config = config;
        _entityReader = new EntityReader(attacher, config);
        _esp = new EspFeature(config);
        _aimbot = new AimbotFeature(attacher, config);
        _radar = new RadarFeature(config);
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => RunAsync(_cts.Token));
    }

    private async Task RunAsync(CancellationToken token)
    {
        var last = Environment.TickCount64;
        while (!token.IsCancellationRequested)
        {
            var now = Environment.TickCount64;
            var delta = now - last;
            if (delta < _config.TickIntervalMs) { await Task.Delay(1, token); continue; }
            last = now;

            try
            {
                var entities = _entityReader.ReadEntities();
                var snapshot = _esp.Build(entities);
                _aimbot.Tick(entities, snapshot);
                _radar.Update(snapshot);
                SnapshotUpdated?.Invoke(snapshot);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[nw-esp] engine tick error: {ex.Message}");
            }
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        try { _loop?.Wait(500); } catch { /* ignored */ }
        _cts?.Dispose();
    }

    public void Dispose() => Stop();
}