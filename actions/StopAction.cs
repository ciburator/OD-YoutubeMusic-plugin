using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

namespace OD_YoutubeMusic_plugin.actions;

[ActionUuid(Uuid = "dev.evaldas.ytmusic.stop")]
public class StopAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        // API does not have explicit stop, use pause as stop.
        await PostAsync("/pause");
        await Manager.ShowOkAsync(args.context);
    }
}