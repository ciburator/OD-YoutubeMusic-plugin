using BarRaider.SdTools;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.like")]
public class LikeAction(ISDConnection connection, InitialPayload payload) : YoutubeMusicActionBase(connection, payload)
{
    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await MusicPlayerService.Like();
        await Connection.ShowOk();
    }
}
