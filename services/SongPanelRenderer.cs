using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using OD_YoutubeMusic_plugin.Models;

namespace OD_YoutubeMusic_plugin.services;

/// <summary>
/// Draws one 72x72 slice of the song panel. Slice 0 = title, 1 = artist, 2 = details.
/// Text wider than the key scrolls horizontally based on the current time.
/// </summary>
public static class SongPanelRenderer
{
    public const int Size = 72;
    public const int SliceCount = 3;

    private const int Padding = 4;
    private const float ScrollPixelsPerSecond = 22f;
    private const float ScrollGap = 24f;
    private const long ScrollPauseMs = 1500;

    private static readonly Color Background = Color.FromArgb(17, 17, 17);

    /// <summary>Returns the image and a key that changes only when the image would look different.</summary>
    public static (Bitmap Image, string Key) Render(SongInfoResponse? info, int slice, long nowMs, Color accent)
    {
        var bitmap = new Bitmap(Size, Size);
        using var g = Graphics.FromImage(bitmap);
        g.Clear(Background);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        string key = slice switch
        {
            0 => DrawScrollingLine(g, info == null ? "No Music" : Fallback(info.Title, "No Title"),
                new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel), Color.White, nowMs),
            1 => DrawScrollingLine(g, info == null ? "" : Fallback(info.Artist, "No Artist"),
                new Font("Segoe UI", 13, FontStyle.Regular, GraphicsUnit.Pixel), Color.FromArgb(190, 190, 190), nowMs),
            _ => DrawDetails(g, info, accent)
        };

        return (bitmap, $"{slice}|{key}|{accent.ToArgb()}");
    }

    private static string DrawScrollingLine(Graphics g, string text, Font font, Color color, long nowMs)
    {
        using var _ = font;
        using var brush = new SolidBrush(color);

        var format = StringFormat.GenericTypographic;
        var textWidth = g.MeasureString(text, font, int.MaxValue, format).Width;
        var y = (Size - font.Height) / 2f;
        var available = Size - 2 * Padding;

        if (textWidth <= available)
        {
            g.DrawString(text, font, brush, (Size - textWidth) / 2f, y, format);
            return text;
        }

        var cycle = textWidth + ScrollGap;
        var travelMs = (long)(cycle / ScrollPixelsPerSecond * 1000);
        var t = nowMs % (travelMs + ScrollPauseMs);
        var offset = t < ScrollPauseMs ? 0f : (t - ScrollPauseMs) / 1000f * ScrollPixelsPerSecond;

        g.SetClip(new RectangleF(Padding, 0, available, Size));
        g.DrawString(text, font, brush, Padding - offset, y, format);
        g.DrawString(text, font, brush, Padding - offset + cycle, y, format);
        g.ResetClip();

        return $"{text}|{(int)offset}";
    }

    private static string DrawDetails(Graphics g, SongInfoResponse? info, Color accentColor)
    {
        if (info == null)
            return "";

        using var font = new Font("Segoe UI", 12, FontStyle.Regular, GraphicsUnit.Pixel);
        using var white = new SolidBrush(Color.White);
        using var gray = new SolidBrush(Color.FromArgb(160, 160, 160));
        using var center = new StringFormat(StringFormat.GenericTypographic) { Alignment = StringAlignment.Center };

        var views = info.Views.HasValue ? $"{FormatCount(info.Views.Value)} views" : "";
        var time = $"{FormatTime(info.ElapsedSeconds)} / {FormatTime(info.SongDuration)}";

        g.DrawString(views, font, gray, new RectangleF(0, 10, Size, 16), center);
        g.DrawString(time, font, white, new RectangleF(0, 30, Size, 16), center);

        var barWidth = Size - 2 * Padding - 4;
        var progress = info.SongDuration > 0 ? Math.Clamp(info.ElapsedSeconds / info.SongDuration, 0, 1) : 0;
        var filled = (int)(barWidth * progress);
        using var track = new SolidBrush(Color.FromArgb(60, 60, 60));
        using var accent = new SolidBrush(accentColor);
        g.FillRectangle(track, Padding + 2, 56, barWidth, 4);
        g.FillRectangle(accent, Padding + 2, 56, filled, 4);

        return $"{views}|{time}|{filled}";
    }

    private static string Fallback(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;

    private static string FormatTime(double seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Max(0, seconds));
        return t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{t.Minutes}:{t.Seconds:00}";
    }

    private static string FormatCount(long n) => n switch
    {
        >= 1_000_000_000 => $"{n / 1_000_000_000d:0.#}B",
        >= 1_000_000 => $"{n / 1_000_000d:0.#}M",
        >= 1_000 => $"{n / 1_000d:0.#}K",
        _ => n.ToString()
    };
}
