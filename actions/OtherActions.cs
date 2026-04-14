namespace OD_YoutubeMusic_plugin.actions;

using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

[ActionUuid(Uuid = "com.krusna.ytmusic.stop")]
public class StopAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        // API does not have explicit stop, use pause as stop.
        await PostAsync("/pause");
        await Manager.ShowOkAsync(args.context);
    }
}

[ActionUuid(Uuid = "com.krusna.ytmusic.next")]
public class NextAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/next");
        await Manager.ShowOkAsync(args.context);
    }
}

[ActionUuid(Uuid = "com.krusna.ytmusic.previous")]
public class PreviousAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/previous");
        await Manager.ShowOkAsync(args.context);
    }
}

[ActionUuid(Uuid = "com.krusna.ytmusic.like")]
public class LikeAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/like");
        await Manager.ShowOkAsync(args.context);
    }
}

[ActionUuid(Uuid = "com.krusna.ytmusic.dislike")]
public class DislikeAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/dislike");
        await Manager.ShowOkAsync(args.context);
    }
}