using System;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;
using NwEspOverlay.Engine;
using NwEspOverlay.Shared.Overlay;

namespace NwEspOverlay.Ipc;

public sealed class OverlayIpcServer
{
    private readonly EspEngine _engine;
    private readonly string _pipeName;
    private CancellationTokenSource? _cts;
    private Task? _acceptLoop;

    public OverlayIpcServer(EspEngine engine, string pipeName)
    {
        _engine = engine;
        _pipeName = pipeName;
        _engine.SnapshotUpdated += OnSnapshot;
    }

    private byte[]? _lastSerialized;
    private readonly object _lock = new();

    private void OnSnapshot(EspSnapshot snap)
    {
        var bytes = MessagePackSerializer.Serialize(snap);
        lock (_lock) { _lastSerialized = bytes; }
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();
        _acceptLoop = Task.Run(() => AcceptLoopAsync(_cts.Token));
    }

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                using var server = new NamedPipeServerStream(_pipeName, PipeDirection.InOut, 4, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                await server.WaitForConnectionAsync(token);
                var latest = _lastSerialized;
                if (latest is not null) await server.WriteAsync(latest, token);
                await server.FlushAsync(token);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex) { Console.Error.WriteLine($"[nw-esp] ipc: {ex.Message}"); }
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        try { _acceptLoop?.Wait(500); } catch { }
        _cts?.Dispose();
    }
}