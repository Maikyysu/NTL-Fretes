using NTSoluções;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace NTSoluções.Utilitys
{
    public static class GraphicsExtensions
    {
        public static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();

            int maxRadius = Math.Min(rect.Width, rect.Height) / 2;
            int safeRadius = Math.Min(radius, maxRadius);

            int d = safeRadius * 2;

            if (safeRadius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        public static Color Lerp(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t)
            );
        }

        public static Color Adjust(Color color, float amount)
        {
            int r = color.R;
            int g = color.G;
            int b = color.B;

            if (amount > 0)
            {
                r += (int)((255 - r) * amount);
                g += (int)((255 - g) * amount);
                b += (int)((255 - b) * amount);
            }
            else
            {
                r += (int)(r * amount);
                g += (int)(g * amount);
                b += (int)(b * amount);
            }

            return Color.FromArgb(color.A, r, g, b);
        }
    }
}
