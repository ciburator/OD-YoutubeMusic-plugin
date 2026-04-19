namespace OD_YoutubeMusic_plugin.actions;

using System.Threading.Tasks;
using StreamDeckLib;
using StreamDeckLib.Messages;

[ActionUuid(Uuid = "dev.evaldas.ytmusic.songinfo")]
public class SongInfoAction : YoutubeMusicActionBase
{
    public override async Task OnKeyUp(StreamDeckEventPayload args)
    {
        await UpdateInfo(args);
    }

    public override async Task OnWillAppear(StreamDeckEventPayload args)
    {
        await base.OnWillAppear(args);
        await UpdateInfo(args);
    }

    private async Task UpdateInfo(StreamDeckEventPayload args)
    {
        var info = await GetAsync<SongInfoResponse>("/song");
        if (info != null)
        {
            var title = info.Title ?? "No Title";
            var artist = info.Artist ?? "No Artist";
            await Manager.SetTitleAsync(args.context, $"{title}\n{artist}");
        }
        else
        {
            await Manager.SetTitleAsync(args.context, "No Music");
        }
    }

    private class SongInfoResponse
    {
        public string Title { get; set; }
        public string Artist { get; set; }
    }
}