using System;
using System.IO;
using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Configuration;
using Serilog.Settings.Configuration;

namespace OD_YoutubeMusic_plugin.services;

/// <summary>One service (and one cache) per port, shared by every action instance.</summary>
public static class MusicPlayerServiceProvider
{
    private static readonly ConcurrentDictionary<int, IMusicPlayerService> Services = new();
    private static readonly Lazy<ILogger> LazyLogger = new(CreateLogger);

    public static ILogger Logger => LazyLogger.Value;

    public static IMusicPlayerService For(int? port)
    {
        var key = port ?? 26538;
        return Services.GetOrAdd(key, p => new MusicPlayerService(LazyLogger.Value, null, p));
    }

    private static ILogger CreateLogger()
    {
        // The logger is used inside error handlers, so it must never throw itself.
        try
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Assemblies are given explicitly: automatic discovery does not work in a single-file publish.
            var options = new ConfigurationReaderOptions(
                typeof(ConsoleLoggerConfigurationExtensions).Assembly,
                typeof(FileLoggerConfigurationExtensions).Assembly);

            return new LoggerConfiguration()
                .ReadFrom.Configuration(configuration, options)
                .CreateLogger();
        }
        catch (Exception e)
        {
            var fallback = new LoggerConfiguration()
                .WriteTo.File(Path.Combine(AppContext.BaseDirectory, "log", "plugin.log"), rollingInterval: RollingInterval.Day)
                .CreateLogger();
            fallback.Error(e, "Could not configure logging from appsettings.json");
            return fallback;
        }
    }
}
