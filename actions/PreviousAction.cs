using BarRaider.SdTools;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.previous")]
public class PreviousAction : YoutubeMusicActionBase
{
    public PreviousAction(ISDConnection connection, InitialPayload payload)
        : base(connection, payload) { }

    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await MusicPlayerService.PreviousSong();
        await Connection.ShowOk();
    }
}
