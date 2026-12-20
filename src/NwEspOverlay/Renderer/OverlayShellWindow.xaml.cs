using System.Windows;
using NwEspOverlay.Engine;
using NwEspOverlay.Shared.Overlay;

namespace NwEspOverlay.Renderer;

public partial class OverlayShellWindow : Window
{
    private readonly EspEngine _engine;

    public OverlayShellWindow(EspEngine engine)
    {
        InitializeComponent();
        _engine = engine;
        _engine.SnapshotUpdated += OnSnapshot;
    }

    private void OnSnapshot(EspSnapshot snap)
    {
        Dispatcher.InvokeAsync(() =>
        {
            StatusText.Text = $"attached · boxes={snap.Boxes.Count}";
        });
    }

    protected override void OnClosed(System.EventArgs e)
    {
        _engine.SnapshotUpdated -= OnSnapshot;
        base.OnClosed(e);
    }
}