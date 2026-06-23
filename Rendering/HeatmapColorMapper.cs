using System;
using Windows.UI;

namespace TypeHeat.Rendering
{
    public class HeatmapColorMapper
    {
        private static readonly Color[] Gradient =
        {
            Color.FromArgb(255, 30, 30, 30),
            Color.FromArgb(255, 50, 80, 180),
            Color.FromArgb(255, 40, 170, 200),
            Color.FromArgb(255, 60, 180, 80),
            Color.FromArgb(255, 230, 200, 50),
            Color.FromArgb(255, 240, 80, 50),
            Color.FromArgb(255, 255, 255, 255),
        };

        public Color MapToColor(long count, long maxCount, bool useLogScale = true)
        {
            if (count == 0 || maxCount == 0) return Gradient[0];

            double ratio = useLogScale
                ? Math.Log(count + 1) / Math.Log(maxCount + 1)
                : (double)count / maxCount;
            ratio = Math.Clamp(ratio, 0, 1);

            double scaled = ratio * (Gradient.Length - 1);
            int index = (int)scaled;
            double fraction = scaled - index;
            if (index >= Gradient.Length - 1) return Gradient[^1];
            return Interpolate(Gradient[index], Gradient[index + 1], fraction);
        }

        public Color GetLabelColor(Color bg)
        {
            double luminance = bg.R * 0.299 + bg.G * 0.587 + bg.B * 0.114;
            return luminance > 128 ? Color.FromArgb(255, 0, 0, 0) : Color.FromArgb(255, 255, 255, 255);
        }

        private static Color Interpolate(Color a, Color b, double t) =>
            Color.FromArgb(255,
                (byte)(a.R + (b.R - a.R) * t),
                (byte)(a.G + (b.G - a.G) * t),
                (byte)(a.B + (b.B - a.B) * t));
    }
}
