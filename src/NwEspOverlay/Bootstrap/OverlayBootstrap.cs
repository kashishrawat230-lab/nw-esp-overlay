using System;
using System.IO;
using System.Windows;
using NwEspOverlay.Engine;
using NwEspOverlay.Ipc;
using NwEspOverlay.Shared.Config;

namespace NwEspOverlay.Bootstrap;

public sealed class OverlayBootstrap
{
    private readonly string[] _args;
    private readonly NwConfig _config;
    private NwProcessAttacher? _attacher;
    private EspEngine? _engine;
    private OverlayIpcServer? _ipc;

    public OverlayBootstrap(string[] args)
    {
        _args = args;
        var path = Path.Combine(AppContext.BaseDirectory, "config", "nw-esp.default.json");
        _config = NwConfig.LoadOrDefault(path);
    }

    public bool Preflight()
    {
        if (!File.Exists(_config.GameProcessName)) { /* process name is not a path */ }
        return !string.IsNullOrWhiteSpace(_config.GameProcessName) && File.Exists(_config.EntityMapPath);
    }

    public void Attach()
    {
        _attacher = new NwProcessAttacher(_config);
        _attacher.Attach();
        _engine = new EspEngine(_attacher, _config);
        _engine.Start();
        _ipc = new OverlayIpcServer(_engine, _config.IpcPipeName);
        _ipc.Start();
    }

    public Window CreateMainWindow() => new OverlayShellWindow(_engine!);

    public void Shutdown()
    {
        _ipc?.Stop();
        _engine?.Stop();
        _attacher?.Detach();
    }
}