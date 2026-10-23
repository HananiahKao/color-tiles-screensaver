using System.Drawing;

namespace ColorTilesScreensaver;

public struct TileColor
{
    public double Hue;
    public double Saturation;
    public double Brightness;

    public TileColor(double hue, double saturation, double brightness)
    {
        Hue = hue;
        Saturation = saturation;
        Brightness = brightness;
    }

    public Color ToColor() => ColorUtils.HsbToRgb(Hue, Saturation, Brightness);
}
