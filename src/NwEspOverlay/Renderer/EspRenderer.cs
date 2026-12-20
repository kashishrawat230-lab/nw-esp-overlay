using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NwEspOverlay.Shared.Overlay;

namespace NwEspOverlay.Renderer;

public sealed class EspRenderer
{
    private readonly Canvas _canvas;
    private readonly Brush _enemyBrush = new SolidColorBrush(Color.FromArgb(255, 230, 70, 70));
    private readonly Brush _teamBrush = new SolidColorBrush(Color.FromArgb(255, 70, 170, 230));

    public EspRenderer(Canvas canvas) => _canvas = canvas;

    public void Draw(EspSnapshot snapshot)
    {
        _canvas.Children.Clear();
        foreach (var box in snapshot.Boxes)
        {
            var rect = new Rectangle
            {
                Width = box.Width,
                Height = box.Height,
                Stroke = box.Team == 0 ? _enemyBrush : _teamBrush,
                StrokeThickness = 1.5,
            };
            Canvas.SetLeft(rect, box.Screen.X - box.Width / 2);
            Canvas.SetTop(rect, box.Screen.Y - box.Height);
            _canvas.Children.Add(rect);
        }
    }
}