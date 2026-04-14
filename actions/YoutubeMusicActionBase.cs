namespace OD_YoutubeMusic_plugin.actions;

using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Models;
using StreamDeckLib;

public abstract class YoutubeMusicActionBase : BaseStreamDeckActionWithSettingsModel<YoutubeMusicSettingsModel>
{
    private static readonly HttpClient HttpClient = new HttpClient();

    private string GetBaseUrl()
    {
        var port = SettingsModel.Port ?? "26538";
        return $"http://localhost:{port}/api/v1";
    }

    protected async Task<bool> PostAsync(string endpoint, object data = null)
    {
        try
        {
            var url = $"{GetBaseUrl()}/{endpoint.TrimStart('/')}";
            var content = data != null 
                ? new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json") 
                : null;
                
            var response = await HttpClient.PostAsync(url, content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            // In a real plugin we might log this
            return false;
        }
    }

    protected async Task<T> GetAsync<T>(string endpoint)
    {
        try
        {
            var url = $"{GetBaseUrl()}/{endpoint.TrimStart('/')}";
            var response = await HttpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(json);
            }
        }
        catch
        {
            // Ignore
        }
        return default;
    }
}