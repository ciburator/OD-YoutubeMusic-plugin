using BarRaider.SdTools;

namespace OD_YoutubeMusic_plugin.actions;

public class ToggleMuteAction(
    ISDConnection connection, 
    InitialPayload payload) : YoutubeMusicActionBase(connection, payload)
{
    public async override void KeyPressed(KeyPayload payload)
    {
        await ExecuteCommand(() => MusicPlayerService.ToggleMute(), showOk: false);
    }

    public override void KeyReleased(KeyPayload payload)
    {
    }
}