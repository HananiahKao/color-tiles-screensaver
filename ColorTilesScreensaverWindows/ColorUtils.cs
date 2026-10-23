using System.Drawing;

namespace ColorTilesScreensaver;

public static class ColorUtils
{
    /// <summary>
    /// Standard HSV/HSB-to-RGB conversion. System.Drawing.Color has no HSB constructor,
    /// so this reproduces what AppKit's NSColor(hue:saturation:brightness:alpha:) does.
    /// h, s, b are all expected in the 0..1 range.
    /// </summary>
    public static Color HsbToRgb(double h, double s, double b)
    {
        double r, g, bl;

        if (s <= 0)
        {
            r = g = bl = b;
        }
        else
        {
            double hh = (h * 6.0) % 6.0;
            if (hh < 0) hh += 6.0;
            int i = (int)hh;
            double f = hh - i;
            double p = b * (1 - s);
            double q = b * (1 - s * f);
            double t = b * (1 - s * (1 - f));

            switch (i)
            {
                case 0: r = b; g = t; bl = p; break;
                case 1: r = q; g = b; bl = p; break;
                case 2: r = p; g = b; bl = t; break;
                case 3: r = p; g = q; bl = b; break;
                case 4: r = t; g = p; bl = b; break;
                default: r = b; g = p; bl = q; break;
            }
        }

        int Scale(double v) => Math.Clamp((int)Math.Round(v * 255.0), 0, 255);

        return Color.FromArgb(255, Scale(r), Scale(g), Scale(bl));
    }
}
