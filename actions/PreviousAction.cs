using BarRaider.SdTools;
using OD_YoutubeMusic_plugin.services;

namespace OD_YoutubeMusic_plugin.actions;

[PluginActionId("dev.krusna.ytmusic.previous")]
public class PreviousAction : YoutubeMusicActionBase
{
    public PreviousAction(ISDConnection connection, InitialPayload payload)
        : base(connection, payload) { }

    protected override KeyIcon? StaticIcon => KeyIcon.Previous;

    public override void KeyPressed(KeyPayload payload) { }

    public override async void KeyReleased(KeyPayload payload)
    {
        await ExecuteCommand(() => MusicPlayerService.PreviousSong());
    }
}
