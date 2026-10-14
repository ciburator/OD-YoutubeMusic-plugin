namespace OD_YoutubeMusic_plugin.actions;

using System.Threading.Tasks;
using BarRaider.SdTools;
using OD_YoutubeMusic_plugin.services;

[PluginActionId("dev.krusna.ytmusic.playpause")]
public class PlayPauseAction : YoutubeMusicActionBase
{
    private bool? _shownPaused;

    public PlayPauseAction(ISDConnection connection, InitialPayload payload)
        : base(connection, payload)
    {
        _ = RunSafe(() => SyncState(force: true));
    }

    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await ExecuteCommand(() => MusicPlayerService.TogglePlay(), showOk: false);
        // Stream Deck flips the key state by itself on press, so the cached value is
        // no longer what is displayed - always push the real state afterwards.
        await RunSafe(async () =>
        {
            await Task.Delay(150);
            await SyncState(force: true);
        });
    }

    // Poll so changes made outside the key (browser, other keys, track end) are reflected.
    public override async void OnTick()
    {
        await RunSafe(() => SyncState(force: false));
    }

    private async Task SyncState(bool force)
    {
        var info = await MusicPlayerService.GetSongInfo();
        if (info == null)
            return;

        if (!force && _shownPaused == info.IsPaused)
            return;

        _shownPaused = info.IsPaused;
        await Connection.SetStateAsync(info.IsPaused ? 0u : 1u);
        // drawn explicitly: independent of the states stored with the key and uses the accent color
        using var image = IconRenderer.Render(info.IsPaused ? KeyIcon.Play : KeyIcon.Pause, Accent);
        await Connection.SetImageAsync(image);
    }

    protected override Task OnSettingsChanged() => SyncState(force: true);
}
