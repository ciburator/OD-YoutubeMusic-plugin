namespace OD_YoutubeMusic_plugin.actions;

using BarRaider.SdTools;
using System;
using System.Drawing;
using System.Threading.Tasks;
using Models;
using services;

public abstract class YoutubeMusicActionBase : KeypadBase
{
    private static readonly Color DefaultAccent = Color.FromArgb(229, 57, 53);

    private SettingsModel Settings { get; set; }
    // resolved per use so a changed port in settings takes effect immediately
    protected IMusicPlayerService MusicPlayerService => MusicPlayerServiceProvider.For(Settings.Port);
    
    protected YoutubeMusicActionBase(ISDConnection connection, 
        InitialPayload payload) : base(connection, payload)
    {
        Settings = payload.Settings?.ToObject<SettingsModel>() ?? new SettingsModel();
        _ = RunSafe(ShowStaticIcon);
    }

    protected Color Accent => IconRenderer.ParseColor(Settings.AccentColor, DefaultAccent);

    /// <summary>Icon for actions without state; drawn in the accent color and redrawn when it changes.</summary>
    protected virtual KeyIcon? StaticIcon => null;

    /// <summary>Called after the settings (port, color) changed, so actions can redraw.</summary>
    protected virtual Task OnSettingsChanged() => ShowStaticIcon();

    private async Task ShowStaticIcon()
    {
        if (StaticIcon is not { } icon)
            return;

        using var image = IconRenderer.Render(icon, Accent);
        await Connection.SetImageAsync(image);
    }
    
    /// <summary>
    /// Runs a command against the player and shows OK on success or an alert when the
    /// request failed (e.g. the API server is not reachable).
    /// </summary>
    protected async Task ExecuteCommand(Func<Task<bool>> command, bool showOk = true)
    {
        var success = false;
        try
        {
            success = await command();
        }
        catch (Exception e)
        {
            MusicPlayerServiceProvider.Logger.Error(e, "Command failed in {Action}", GetType().Name);
        }

        await RunSafe(() => success
            ? (showOk ? Connection.ShowOk() : Task.CompletedTask)
            : Connection.ShowAlert());
    }

    /// <summary>
    /// For async void handlers: an unhandled exception there would crash the plugin process.
    /// </summary>
    protected static async Task RunSafe(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception e)
        {
            MusicPlayerServiceProvider.Logger.Error(e, "Unhandled error in action handler");
        }
    }

    public override void ReceivedSettings(ReceivedSettingsPayload payload)
    {
        Settings = payload.Settings?.ToObject<SettingsModel>() ?? new SettingsModel();
        _ = RunSafe(OnSettingsChanged);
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