using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NwEspOverlay.Features;
using NwEspOverlay.Shared.Config;

namespace NwEspOverlay.Renderer;

public sealed class RadarRenderer
{
    private readonly Canvas _canvas;
    private readonly RadarFeature _radar;
    private readonly NwConfig _config;

    public RadarRenderer(Canvas canvas, RadarFeature radar, NwConfig config)
    {
        _canvas = canvas;
        _radar = radar;
        _config = config;
    }

    public void Draw()
    {
        _canvas.Children.Clear();
        var radius = _config.RadarMaxDistance;
        var centerX = _canvas.ActualWidth / 2;
        var centerY = _canvas.ActualHeight / 2;

        foreach (var blip in _radar.Blips)
        {
            var dot = new Ellipse
            {
                Width = 4,
                Height = 4,
                Fill = blip.Team == _config.LocalTeam ? Brushes.DeepSkyBlue : Brushes.OrangeRed,
            };
            Canvas.SetLeft(dot, centerX + blip.X * 0.3 - 2);
            Canvas.SetTop(dot, centerY + blip.Y * 0.3 - 2);
            _canvas.Children.Add(dot);
        }
    }
}