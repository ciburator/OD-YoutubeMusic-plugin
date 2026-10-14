using System.Threading.Tasks;

namespace OD_YoutubeMusic_plugin.actions;

using BarRaider.SdTools;

[PluginActionId("dev.krusna.ytmusic.songinfo")]
public class SongInfoAction : YoutubeMusicActionBase
{
    public SongInfoAction(ISDConnection connection, InitialPayload payload)
        : base(connection, payload)
    {
        _ = RunSafe(UpdateInfo);
    }

    public override void KeyPressed(KeyPayload payload)
    {
        return;
    }

    public override void KeyReleased(KeyPayload payload)
    {
        return;
    }

    public async override void OnTick()
    {
        await RunSafe(UpdateInfo);
    }

    private async Task UpdateInfo()
    {
        var info = await MusicPlayerService.GetSongInfo();
        
        if (info != null)
            await Connection.SetTitleAsync($"{info.Title ?? "No Title"}\n{info.Artist ?? "No Artist"}");
        else
            await Connection.SetTitleAsync("No Music");
    }
}
