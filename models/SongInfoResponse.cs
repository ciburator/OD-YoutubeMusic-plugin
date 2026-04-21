using Newtonsoft.Json;

namespace OD_YoutubeMusic_plugin.Models;

public class SongInfoResponse
{
    [JsonProperty("isPaused")]
    public bool IsPaused { get; set; }

    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("artist")]
    public string Artist { get; set; }
}
