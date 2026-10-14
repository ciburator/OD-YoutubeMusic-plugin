using System;
using System.Threading;
using System.Threading.Tasks;
using BarRaider.SdTools;
using OD_YoutubeMusic_plugin.services;

namespace OD_YoutubeMusic_plugin.actions;

/// <summary>
/// Meant to be placed on three vertically stacked keys (e.g. the display-only strip of the AKP153E):
/// the top key shows the title, the middle one the artist, the bottom one views, time and progress.
/// The slice is derived from the key's row, all instances share the cached player state.
/// </summary>
[PluginActionId("dev.krusna.ytmusic.songpanel")]
public class SongPanelAction : YoutubeMusicActionBase
{
    private const int FrameIntervalMs = 200;

    private readonly int _slice;
    private readonly Timer _timer;
    private int _rendering;
    private string? _lastKey;

    public SongPanelAction(ISDConnection connection, InitialPayload payload)
        : base(connection, payload)
    {
        _slice = SliceFor(payload.Coordinates?.Column ?? 0, payload.Coordinates?.Row ?? 0);

        MusicPlayerServiceProvider.Logger.Information(
            "SongPanel instance: column={Column} row={Row} -> slice {Slice}",
            payload.Coordinates?.Column, payload.Coordinates?.Row, _slice);

        _timer = new Timer(_ => _ = RunSafe(Refresh), null, 0, FrameIntervalMs);
    }

    // OpenDeck reports the strip as column 5/11/17 with row 0 (a grid of 6 columns x 3 rows read as one
    // row), a 5x3 grid reports the strip as column 5 with rows 0..2.
    private static int SliceFor(int column, int row)
    {
        var slice = row != 0 ? row : column / 6;
        return ((slice % SongPanelRenderer.SliceCount) + SongPanelRenderer.SliceCount) % SongPanelRenderer.SliceCount;
    }

    protected override Task OnSettingsChanged()
    {
        _lastKey = null;
        return Task.CompletedTask;
    }

    public override void KeyPressed(KeyPayload payload) { }

    public override void KeyReleased(KeyPayload payload) { }

    private async Task Refresh()
    {
        // skip a frame instead of piling up when the player or the device is slow
        if (Interlocked.Exchange(ref _rendering, 1) == 1)
            return;

        try
        {
            var info = await MusicPlayerService.GetSongInfo();
            var (image, key) = SongPanelRenderer.Render(info, _slice, Environment.TickCount64, Accent);
            using (image)
            {
                if (key == _lastKey)
                    return;

                _lastKey = key;
                await Connection.SetImageAsync(image);
            }
        }
        finally
        {
            Interlocked.Exchange(ref _rendering, 0);
        }
    }

    public override void Dispose()
    {
        _timer.Dispose();
        base.Dispose();
    }
}
