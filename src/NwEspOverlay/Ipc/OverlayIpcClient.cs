using System;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;
using NwEspOverlay.Shared.Overlay;

namespace NwEspOverlay.Ipc;

public sealed class OverlayIpcClient
{
    private readonly string _pipeName;

    public OverlayIpcClient(string pipeName) => _pipeName = pipeName;

    public async Task<EspSnapshot?> RequestSnapshotAsync(CancellationToken token = default)
    {
        using var client = new NamedPipeClientStream(".", _pipeName, PipeDirection.In, PipeOptions.Asynchronous);
        await client.ConnectAsync(500, token);
        var buf = new byte[64 * 1024];
        var read = await client.ReadAsync(buf, token);
        if (read <= 0) return null;
        return MessagePackSerializer.Deserialize<EspSnapshot>(buf.AsSpan(0, read).ToArray());
    }
}