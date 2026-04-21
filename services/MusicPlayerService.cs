using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OD_YoutubeMusic_plugin.Models;
using Serilog;

namespace OD_YoutubeMusic_plugin.services;

public class MusicPlayerService(ILogger logger, string? address, int? port) : IMusicPlayerService
{
    private static readonly HttpClient HttpClient = new HttpClient();
    private string BaseUrl => $"http://{address ?? "localhost"}:{port ?? 26538}/api/v1";

    public async Task<bool> TogglePlay()
    {
        var url = $"{BaseUrl}/toggle-play";
        return await PostSimple(url);
    }
    
    public async Task<bool> NextSong()
    {
        var url = $"{BaseUrl}/next";
        return await PostSimple(url);
    }
    
    public async Task<bool> PreviousSong()
    {
        var url = $"{BaseUrl}/previous";
        return await PostSimple(url);
    }
    
    public async Task<bool> Like()
    {
        var url = $"{BaseUrl}/like";
        return await PostSimple(url);
    }
    
    public async Task<bool> Dislike()
    {
        var url = $"{BaseUrl}/dislike";
        return await PostSimple(url);
    }
    
    public async Task<bool> ToggleMute()
    {
        var url = $"{BaseUrl}/toggle-mute";
        return await PostSimple(url);
    }
    
    public async Task<SongInfoResponse> GetSongInfo()
    {
        var url = $"{BaseUrl}/song";
        return await Get<SongInfoResponse>(url);
    }

    private async Task<bool> PostSimple(string url)
    {
        try
        {
            var response = await HttpClient.PostAsync(url, null);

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
    
    Task<bool> ToggleMute();

    Task<SongInfoResponse> GetSongInfo();
}