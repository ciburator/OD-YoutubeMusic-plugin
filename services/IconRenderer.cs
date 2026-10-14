using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace OD_YoutubeMusic_plugin.services;

public enum KeyIcon
{
    Play,
    Pause,
    Next,
    Previous,
    Like,
    LikeActive,
    Dislike,
    SongInfo,
    Logo
}

/// <summary>
/// Draws all key icons in one style: a rounded tile with a simple glyph, drawn on a 72x72 grid and scaled.
/// "Active" things use the accent color as the tile, the inactive like state is a dark tile.
/// </summary>
public static class IconRenderer
{
    private const float Grid = 72f;
    private static readonly Color DarkTile = Color.FromArgb(42, 42, 42);

    public static Bitmap Render(KeyIcon icon, Color accent, int size = 72)
    {
        var bitmap = new Bitmap(size, size);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        g.ScaleTransform(size / Grid, size / Grid);

        var tile = icon == KeyIcon.Like ? DarkTile : accent;
        using (var tilePath = RoundedRect(2, 2, 68, 68, 14))
        using (var tileBrush = new LinearGradientBrush(new RectangleF(0, 0, Grid, Grid),
                   Lighten(tile, 0.12f), tile, 90f))
        {
            g.FillPath(tileBrush, tilePath);
        }

        using var white = new SolidBrush(Color.White);
        using var whitePen = new Pen(Color.White, 4f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };

        switch (icon)
        {
            case KeyIcon.Play:
                g.FillPolygon(white, [new PointF(28, 20), new PointF(28, 52), new PointF(54, 36)]);
                break;
            case KeyIcon.Pause:
                FillRounded(g, white, 23, 20, 9, 32, 3);
                FillRounded(g, white, 40, 20, 9, 32, 3);
                break;
            case KeyIcon.Next:
                g.FillPolygon(white, [new PointF(20, 21), new PointF(20, 51), new PointF(43, 36)]);
                FillRounded(g, white, 47, 21, 7, 30, 3);
                break;
            case KeyIcon.Previous:
                g.FillPolygon(white, [new PointF(52, 21), new PointF(52, 51), new PointF(29, 36)]);
                FillRounded(g, white, 18, 21, 7, 30, 3);
                break;
            case KeyIcon.Like:
                using (var heart = Heart())
                {
                    using var pen = new Pen(Color.White, 4f) { LineJoin = LineJoin.Round };
                    g.DrawPath(pen, heart);
                }
                break;
            case KeyIcon.LikeActive:
                using (var heart = Heart())
                    g.FillPath(white, heart);
                break;
            case KeyIcon.Dislike:
                using (var heart = Heart())
                    g.FillPath(white, heart);
                using (var crack = new Pen(tile, 4f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLines(crack, [new PointF(37, 21), new PointF(32, 31), new PointF(41, 38), new PointF(34, 47), new PointF(38, 56)]);
                break;
            case KeyIcon.SongInfo:
                g.FillEllipse(white, 20, 40, 18, 13);
                FillRounded(g, white, 34, 18, 5, 29, 2);
                g.FillPolygon(white, [new PointF(37, 18), new PointF(53, 25), new PointF(53, 33), new PointF(37, 27)]);
                break;
            case KeyIcon.Logo:
                using (var font = new Font("Segoe UI", 30, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var format = new StringFormat(StringFormat.GenericTypographic)
                       { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("YM", font, white, new RectangleF(0, 1, Grid, Grid), format);
                break;
        }

        return bitmap;
    }

    public static Color ParseColor(string? hex, Color fallback)
    {
        try
        {
            return string.IsNullOrWhiteSpace(hex) ? fallback : ColorTranslator.FromHtml(hex);
        }
        catch
        {
            return fallback;
        }
    }

    private static GraphicsPath Heart()
    {
        var path = new GraphicsPath();
        path.AddBezier(36, 55, 13, 40, 15, 19, 28, 19);
        path.AddBezier(28, 19, 33, 19, 36, 23, 36, 27);
        path.AddBezier(36, 27, 36, 23, 39, 19, 44, 19);
        path.AddBezier(44, 19, 57, 19, 59, 40, 36, 55);
        path.CloseFigure();
        return path;
    }

    private static void FillRounded(Graphics g, Brush brush, float x, float y, float w, float h, float r)
    {
        using var path = RoundedRect(x, y, w, h, r);
        g.FillPath(brush, path);
    }

    private static GraphicsPath RoundedRect(float x, float y, float w, float h, float r)
    {
        var d = r * 2;
        var path = new GraphicsPath();
        path.AddArc(x, y, d, d, 180, 90);
        path.AddArc(x + w - d, y, d, d, 270, 90);
        path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        path.AddArc(x, y + h - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static Color Lighten(Color c, float amount) => Color.FromArgb(
        c.A,
        (int)(c.R + (255 - c.R) * amount),
        (int)(c.G + (255 - c.G) * amount),
        (int)(c.B + (255 - c.B) * amount));
}
