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

    [JsonProperty("views")]
    public long? Views { get; set; }

    [JsonProperty("album")]
    public string? Album { get; set; }

    [JsonProperty("songDuration")]
    public double SongDuration { get; set; }

    [JsonProperty("elapsedSeconds")]
    public double ElapsedSeconds { get; set; }
}
