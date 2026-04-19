using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

namespace OD_YoutubeMusic_plugin.actions;

[ActionUuid(Uuid = "dev.evaldas.ytmusic.like")]
public class LikeAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/like");
        await Manager.ShowOkAsync(args.context);
    }
}