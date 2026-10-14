using Newtonsoft.Json;

namespace OD_YoutubeMusic_plugin.Models;

public class LikeStateResponse
{
    [JsonProperty("state")]
    public string? State { get; set; }
}
