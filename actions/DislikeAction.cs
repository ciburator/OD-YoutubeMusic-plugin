namespace OD_YoutubeMusic_plugin.actions;

using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

[ActionUuid(Uuid = "dev.evaldas.ytmusic.dislike")]
public class DislikeAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/dislike");
        await Manager.ShowOkAsync(args.context);
    }
}