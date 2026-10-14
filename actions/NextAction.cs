using BarRaider.SdTools;
using OD_YoutubeMusic_plugin.services;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.next")]
public class NextAction(
    ISDConnection connection, 
    InitialPayload payload) : YoutubeMusicActionBase(connection, payload)
{
    protected override KeyIcon? StaticIcon => KeyIcon.Next;

    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await ExecuteCommand(() => MusicPlayerService.NextSong());
    }
}
