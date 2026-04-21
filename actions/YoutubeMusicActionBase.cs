namespace OD_YoutubeMusic_plugin.actions;

using BarRaider.SdTools;
using Microsoft.Extensions.Configuration;
using Models;
using services;
using Serilog;

public abstract class YoutubeMusicActionBase : KeypadBase
{
    private SettingsModel Settings { get; }
    protected IMusicPlayerService MusicPlayerService { get; private set; }
    
    protected YoutubeMusicActionBase(ISDConnection connection, 
        InitialPayload payload) : base(connection, payload)
    {
        Settings = payload.Settings?.ToObject<SettingsModel>() ?? new SettingsModel();
        
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
        
        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();
        
        MusicPlayerService = new MusicPlayerService(logger, null, Settings.Port);
    }
    
    public override void ReceivedSettings(ReceivedSettingsPayload payload)
    {
        Tools.AutoPopulateSettings(Settings, payload.Settings);
    }

    public override void ReceivedGlobalSettings(ReceivedGlobalSettingsPayload payload)
    {
    }

    public override void OnTick()
    {
    }

    public override void Dispose()
    {
    }
}