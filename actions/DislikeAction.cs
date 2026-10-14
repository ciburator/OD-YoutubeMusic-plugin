using BarRaider.SdTools;
using OD_YoutubeMusic_plugin.services;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.dislike")]
public class DislikeAction(ISDConnection connection, InitialPayload payload)
    : YoutubeMusicActionBase(connection, payload)
{
    protected override KeyIcon? StaticIcon => KeyIcon.Dislike;

    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await ExecuteCommand(() => MusicPlayerService.Dislike());
    }
}
