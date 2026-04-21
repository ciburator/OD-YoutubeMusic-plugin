using BarRaider.SdTools;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.next")]
public class NextAction(
    ISDConnection connection, 
    InitialPayload payload) : YoutubeMusicActionBase(connection, payload)
{
    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await MusicPlayerService.NextSong();
        await Connection.ShowOk();
    }
}
