namespace OD_YoutubeMusic_plugin.actions;

using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

[ActionUuid(Uuid = "dev.evaldas.ytmusic.playpause")]
public class PlayPauseAction : YoutubeMusicActionBase
{
    public override Task OnKeyDown(StreamDeckEventPayload args)
    {
        return base.OnKeyDown(args);
    }

    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await PostAsync("/toggle-play");
        await UpdateState(args);
    }

    public override async Task OnWillAppear(StreamDeckEventPayload args)
    {
        await base.OnWillAppear(args);
        await UpdateState(args);
    }

    private async Task UpdateState(StreamDeckEventPayload args)
    {
        var info = await GetAsync<SongInfoResponse>("/song");
        if (info != null)
        {
            // State 0 is Play (not paused), State 1 is Pause (paused)
            // Actually usually State 0 is default. Let's say 0 is Pause and 1 is Play.
            // If isPaused is true, we want to show "Play" button (State 0).
            // If isPaused is false, we want to show "Pause" button (State 1).
            await Manager.SetStateAsync(args.context, info.IsPaused ? 0 : 1);
        }
    }

    private class SongInfoResponse
    {
        public bool IsPaused { get; set; }
    }
}