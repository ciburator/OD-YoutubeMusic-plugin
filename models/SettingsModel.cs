using Newtonsoft.Json;

namespace OD_YoutubeMusic_plugin.Models;

public class SettingsModel
{
    [JsonProperty("port")]
    public int? Port { get; set; } = 26538;
}