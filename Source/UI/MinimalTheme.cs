using System;
using System.Drawing;
using System.Drawing.Drawing2D;

static class MinimalTheme
{
    internal static readonly Color Background = Color.FromArgb(16, 15, 21);
    internal static readonly Color Surface = Color.FromArgb(25, 24, 32);
    internal static readonly Color Border = Color.FromArgb(59, 54, 70);
    internal static readonly Color Accent = Color.FromArgb(142, 47, 219);

    static readonly Lazy<Bitmap> Artwork = new Lazy<Bitmap>(LoadArtwork);

    static Bitmap LoadArtwork()
    {
        using (var stream = typeof(MinimalTheme).Assembly.GetManifestResourceStream("ClipSnap.MinimalBackground.png"))
        {
            if (stream == null) throw new System.IO.InvalidDataException("Minimal background resource is missing.");
            using (var image = Image.FromStream(stream))
                return new Bitmap(image);
        }
    }

    internal static Bitmap Render(Size size, bool duplicate)
    {
        var image = new Bitmap(Math.Max(1, size.Width), Math.Max(1, size.Height));
        using (var graphics = Graphics.FromImage(image))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var artwork = Artwork.Value;
            float scale = Math.Max(image.Width / (float)artwork.Width, image.Height / (float)artwork.Height);
            float sourceWidth = image.Width / scale;
            float sourceHeight = image.Height / scale;
            var crop = new RectangleF(artwork.Width - sourceWidth, 0, sourceWidth, sourceHeight);
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using (var attributes = new System.Drawing.Imaging.ImageAttributes())
            {
                attributes.SetWrapMode(WrapMode.TileFlipXY);
                graphics.DrawImage(artwork, new Rectangle(Point.Empty, image.Size),
                    crop.X, crop.Y, crop.Width, crop.Height, GraphicsUnit.Pixel, attributes);
            }
            using (var separator = new Pen(Color.FromArgb(39, 36, 46)))
                graphics.DrawLine(separator, 30, 72, image.Width - 30, 72);
            var layout = new HomeMetrics(image.Size, duplicate);
            foreach (var rectangle in layout.Cards(duplicate))
            {
                bool showBackdrop = rectangle == layout.Preview || rectangle == layout.Folder || rectangle == layout.Rows;
                PaintCard(graphics, rectangle, showBackdrop ? ModernHomeVisuals.CardFillAlpha : 255);
            }
        }
        return image;
    }

    static void PaintCard(Graphics graphics, Rectangle rectangle, int fillAlpha)
    {
        if (rectangle.Width < 2 || rectangle.Height < 2) return;
        using (var shape = DayTwoVisuals.Round(rectangle, 18))
        using (var fill = new LinearGradientBrush(rectangle, Color.FromArgb(fillAlpha, 29, 27, 37),
            Color.FromArgb(fillAlpha, 21, 20, 28), 90f))
        using (var border = new Pen(Border))
        {
            graphics.FillPath(fill, shape);
            graphics.DrawPath(border, shape);
        }
    }
}

partial class ClipSnap
{
    internal bool UsesMinimalTheme { get { return downloadPreferences.DarkMinimalism; } }
}
