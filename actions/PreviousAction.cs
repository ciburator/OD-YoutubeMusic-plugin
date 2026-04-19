using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

namespace OD_YoutubeMusic_plugin.actions;

[ActionUuid(Uuid = "dev.evaldas.ytmusic.previous")]
public class PreviousAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/previous");
        await Manager.ShowOkAsync(args.context);
    }
}