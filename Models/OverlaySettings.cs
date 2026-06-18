using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ProductivityOverlay.Models;

public class OverlaySettings
{
    public Color AccentColor { get; set; } = (Color)ColorConverter.ConvertFromString("#00FF41");
    public double FontSize { get; set; } = 14;
    public double Opacity { get; set; } = 0.85;
    public double PosX { get; set; } = 20;
    public double PosY { get; set; } = 20;
}
