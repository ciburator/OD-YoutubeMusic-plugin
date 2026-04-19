using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

namespace OD_YoutubeMusic_plugin.actions;

[ActionUuid(Uuid = "dev.evaldas.ytmusic.next")]
public class NextAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/next");
        await Manager.ShowOkAsync(args.context);
    }
}