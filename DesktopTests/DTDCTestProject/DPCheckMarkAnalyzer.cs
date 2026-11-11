using System.Drawing;

namespace DTDCTests
{
    public sealed record CheckMarkAnalysis(
        Rectangle Box, Rectangle Mark, double Dx, double Dy, double Tolerance, string? Error)
    {
        public bool IsCentered => Error == null && Math.Abs(Dx) <= Tolerance && Math.Abs(Dy) <= Tolerance;
    }

    /// <summary>Measures a glyph inside a filled indicator; rejects an ambiguous frame instead of passing it.</summary>
    public static class DPCheckMarkAnalyzer
    {
        public static CheckMarkAnalysis Analyze(Bitmap checkedImage, Bitmap? uncheckedImage = null)
        {
            CheckMarkAnalysis Error(string reason, Rectangle box = default, Rectangle mark = default) =>
                new(box, mark, double.NaN, double.NaN, double.NaN, reason);
            if (checkedImage.Height < 12 || checkedImage.Width < 8)
                return Error("The checkbox capture is too small.");
            if (uncheckedImage != null && uncheckedImage.Size != checkedImage.Size)
                return Error("The checkbox moved or resized between the unchecked and checked captures.");

            // SettingsCheckBox has a 24-DIP control height and a 12-DIP indicator.
            // Scale tolerances with the capture rather than hard-coding one physical pixel at every DPI.
            double scale = checkedImage.Height / 24.0;
            int bandWidth = Math.Min(checkedImage.Width, (int)Math.Ceiling(18 * scale));
            var blue = new HashSet<Point>();
            for (int y = 0; y < checkedImage.Height; y++)
                for (int x = 0; x < bandWidth; x++)
                {
                    Color pixel = checkedImage.GetPixel(x, y);
                    if (pixel.B > 150 && pixel.B > pixel.R + 60 && pixel.B > pixel.G + 20)
                        blue.Add(new Point(x, y));
                }
            Rectangle box = Components(blue).Select(Bounds)
                .Where(b => Math.Abs(b.Width - b.Height) <= Math.Max(1, scale) &&
                    Math.Abs(b.Width - 12 * scale) <= Math.Max(1, scale * 0.75) &&
                    Math.Abs(b.Height - 12 * scale) <= Math.Max(1, scale * 0.75))
                .OrderByDescending(b => b.Width * b.Height).FirstOrDefault();
            if (box.IsEmpty)
                return Error("A complete filled indicator was not found. Check visibility, hover, theme and DPI; an inner blue area is not the box.");

            Color fill = Color.FromArgb(blue.Where(box.Contains)
                .GroupBy(p => checkedImage.GetPixel(p.X, p.Y).ToArgb())
                .OrderByDescending(group => group.Count()).First().Key);
            var contrast = new HashSet<Point>();
            for (int y = box.Top; y < box.Bottom; y++)
                for (int x = box.Left; x < box.Right; x++)
                {
                    Color pixel = checkedImage.GetPixel(x, y);
                    if (ColorDistance(pixel, fill) > 50)
                        contrast.Add(new Point(x, y));
                }
            // Rounded corners contain the surrounding panel, which is white in the light theme.
            // Remove contrast connected to the outside, rather than assuming a white glyph.
            var exterior = new HashSet<Point>(contrast.Where(p =>
                p.X == box.Left || p.X == box.Right - 1 || p.Y == box.Top || p.Y == box.Bottom - 1));
            var queue = new Queue<Point>(exterior);
            while (queue.Count > 0)
            {
                Point point = queue.Dequeue();
                foreach (Point neighbor in new[] {
                    new Point(point.X - 1, point.Y), new Point(point.X + 1, point.Y),
                    new Point(point.X, point.Y - 1), new Point(point.X, point.Y + 1) })
                    if (contrast.Contains(neighbor) && exterior.Add(neighbor))
                        queue.Enqueue(neighbor);
            }
            contrast.ExceptWith(exterior);
            if (contrast.Count == 0) return Error("No separate check mark was found inside the filled indicator.", box);
            // Measure the stroke core: antialiased fringe must not move its bounds by a pixel.
            int strongest = contrast.Max(p => ColorDistance(checkedImage.GetPixel(p.X, p.Y), fill));
            var foreground = new HashSet<Point>(contrast.Where(p =>
                ColorDistance(checkedImage.GetPixel(p.X, p.Y), fill) >= strongest * 0.7));
            var components = Components(foreground).OrderByDescending(c => c.Count).ToArray();
            var glyph = components[0];
            Rectangle mark = Bounds(glyph);
            if (mark.Left <= box.Left || mark.Top <= box.Top || mark.Right >= box.Right || mark.Bottom >= box.Bottom)
                return Error("The glyph touches the indicator border and cannot be measured without clipping.", box, mark);
            if (mark.Width < Math.Max(2, 3 * scale) || mark.Height < Math.Max(2, 3 * scale) ||
                glyph.Count / (double)(mark.Width * mark.Height) > 0.65)
                return Error("The foreground component does not form a distinct check mark.", box, mark);
            if (components.Skip(1).Any(c => c.Count > Math.Max(1, scale * scale)))
                return Error("Several separate foreground components were found inside the indicator.", box, mark);

            if (uncheckedImage != null)
            {
                // A persistent outline/decoration is not an appearing check mark.
                int changed = glyph.Count(p => ColorDistance(checkedImage.GetPixel(p.X, p.Y),
                    uncheckedImage.GetPixel(p.X, p.Y)) > 20);
                // The unselected fill may be close to the glyph color in either theme.
                // Only reject an unchanged component when the surrounding fill also remained unchanged.
                int changedBlue = blue.Count(p => box.Contains(p) &&
                    ColorDistance(checkedImage.GetPixel(p.X, p.Y), uncheckedImage.GetPixel(p.X, p.Y)) > 20);
                if (changed == 0 && changedBlue == 0)
                    return Error("The foreground component did not appear after checking the control.", box, mark);
            }
            double dx = (mark.Left + mark.Width / 2.0) - (box.Left + box.Width / 2.0);
            double dy = (mark.Top + mark.Height / 2.0) - (box.Top + box.Height / 2.0);
            return new(box, mark, dx, dy, Math.Max(scale, box.Width * 0.08), null);
        }

        static int ColorDistance(Color a, Color b) =>
            Math.Max(Math.Abs(a.R - b.R), Math.Max(Math.Abs(a.G - b.G), Math.Abs(a.B - b.B)));

        static Rectangle Bounds(IEnumerable<Point> points)
        {
            Point[] array = points.ToArray();
            return Rectangle.FromLTRB(array.Min(p => p.X), array.Min(p => p.Y),
                array.Max(p => p.X) + 1, array.Max(p => p.Y) + 1);
        }

        static IEnumerable<HashSet<Point>> Components(HashSet<Point> mask)
        {
            var remaining = new HashSet<Point>(mask);
            while (remaining.Count > 0)
            {
                Point seed = remaining.First();
                var queue = new Queue<Point>();
                var component = new HashSet<Point> { seed };
                remaining.Remove(seed);
                queue.Enqueue(seed);
                while (queue.Count > 0)
                {
                    Point point = queue.Dequeue();
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            var next = new Point(point.X + dx, point.Y + dy);
                            if (remaining.Remove(next)) { component.Add(next); queue.Enqueue(next); }
                        }
                }
                yield return component;
            }
        }
    }
}
