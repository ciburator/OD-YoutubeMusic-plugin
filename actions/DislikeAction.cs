using BarRaider.SdTools;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.dislike")]
public class DislikeAction(ISDConnection connection, InitialPayload payload)
    : YoutubeMusicActionBase(connection, payload)
{
    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await MusicPlayerService.Dislike();
        await Connection.ShowOk();
    }
}
