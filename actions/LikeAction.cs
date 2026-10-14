using System.Threading.Tasks;
using BarRaider.SdTools;
using OD_YoutubeMusic_plugin.services;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.like")]
public class LikeAction : YoutubeMusicActionBase
{
    private bool? _shownLiked;

    public LikeAction(ISDConnection connection, InitialPayload payload) : base(connection, payload)
    {
        _ = RunSafe(() => SyncState(force: true));
    }

    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await ExecuteCommand(() => MusicPlayerService.Like(), showOk: false);
        // Stream Deck flips the key state itself on press - always push the real state.
        await RunSafe(async () =>
        {
            await Task.Delay(150);
            await SyncState(force: true);
        });
    }

    // Poll so song changes and likes made elsewhere are reflected.
    public override async void OnTick()
    {
        await RunSafe(() => SyncState(force: false));
    }

    private async Task SyncState(bool force)
    {
        var liked = await MusicPlayerService.IsLiked();
        if (liked == null || (!force && _shownLiked == liked))
            return;

        _shownLiked = liked;
        await Connection.SetStateAsync(liked.Value ? 1u : 0u);
        // drawn explicitly: keys placed before the second state existed only have one state
        using var image = IconRenderer.Render(liked.Value ? KeyIcon.LikeActive : KeyIcon.Like, Accent);
        await Connection.SetImageAsync(image);
    }

    protected override Task OnSettingsChanged() => SyncState(force: true);
}
