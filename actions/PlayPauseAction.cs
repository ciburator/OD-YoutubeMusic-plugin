namespace OD_YoutubeMusic_plugin.actions;

using System.Threading.Tasks;
using BarRaider.SdTools;

[PluginActionId("dev.krusna.ytmusic.playpause")]
public class PlayPauseAction : YoutubeMusicActionBase
{
    private bool IsPaused { get; set; } = true;
    public PlayPauseAction(ISDConnection connection, InitialPayload payload)
        : base(connection, payload)
    {
        _ = UpdateState();
    }

    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await MusicPlayerService.TogglePlay();
        await UpdateState();
    }

    private async Task UpdateState()
    {
        int retryCount = 0;

        while (retryCount++ < 3)
        {
            var info = await MusicPlayerService.GetSongInfo();
            if (info != null && info.IsPaused != IsPaused)
            {
                this.IsPaused = info.IsPaused;
                await Connection.SetStateAsync(IsPaused ? 0u : 1u);
                break;
            }
            
            System.Threading.Thread.Sleep(100);
        }
    }
}
