using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OD_YoutubeMusic_plugin.Models;
using Serilog;

namespace OD_YoutubeMusic_plugin.services;

public class MusicPlayerService : IMusicPlayerService
{
    private static readonly HttpClient HttpClient = new HttpClient();
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMilliseconds(500);

    private readonly ILogger logger;
    private readonly string baseUrl;
    private readonly CachedValue<SongInfoResponse> songInfo;
    private readonly CachedValue<bool?> likeState;

    public MusicPlayerService(ILogger logger, string? address, int? port)
    {
        this.logger = logger;
        baseUrl = $"http://{address ?? "localhost"}:{port ?? 26538}/api/v1";
        songInfo = new CachedValue<SongInfoResponse>(() => Get<SongInfoResponse>($"{baseUrl}/song"), CacheTtl);
        likeState = new CachedValue<bool?>(FetchLikeState, CacheTtl);
    }

    public Task<bool> TogglePlay() => PostSimple($"{baseUrl}/toggle-play");

    public Task<bool> NextSong() => PostSimple($"{baseUrl}/next");

    public Task<bool> PreviousSong() => PostSimple($"{baseUrl}/previous");

    public Task<bool> Like() => PostSimple($"{baseUrl}/like");

    public Task<bool> Dislike() => PostSimple($"{baseUrl}/dislike");

    public Task<bool> ToggleMute() => PostSimple($"{baseUrl}/toggle-mute");

    public Task<SongInfoResponse> GetSongInfo() => songInfo.Get();

    /// <returns>null when the state could not be read (e.g. the API server is down)</returns>
    public Task<bool?> IsLiked() => likeState.Get();

    private async Task<bool?> FetchLikeState()
    {
        var response = await Get<LikeStateResponse>($"{baseUrl}/like-state");
        if (response == null)
            return null;

        return string.Equals(response.State, "LIKE", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<bool> PostSimple(string url)
    {
        try
        {
            var response = await HttpClient.PostAsync(url, null);

            // the player state changed, don't serve stale cached values
            songInfo.Invalidate();
            likeState.Invalidate();

            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            logger.Error(e, "Error posting to {Url}", url);
            return false;
        }
    }

    private async Task<T> Get<T>(string url)
    {
        try
        {
            var response = await HttpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(json);
            }

            return default;
        }
        catch (Exception e)
        {
            logger.Error(e, "Error getting from {Url}", url);
            return default;
        }
    }
}

public interface IMusicPlayerService
{
    Task<bool> TogglePlay();
    
    Task<bool> NextSong();

    Task<bool> PreviousSong();

    Task<bool> Like();
    
    Task<bool> Dislike();

    Task<bool?> IsLiked();
    
    Task<bool> ToggleMute();

    Task<SongInfoResponse> GetSongInfo();
}