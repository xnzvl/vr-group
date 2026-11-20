using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Simulator.Network;
using Simulator.Network.Impl;
using Simulator.Options;

namespace Simulator;

internal static class Program
{
    private static async Task Main()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        services.AddSingleton<INetwork, UdpClientNetwork>();
        services.AddSingleton<Simulation>();
        services.AddSingleton<Observer>();
        services.AddSingleton<Application>();

        await using var serviceProvider = services.BuildServiceProvider();
        await serviceProvider.GetService<Application>()!.Start();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(
            builder =>
            {
                builder.AddConsole();
                builder.AddDebug();
            }
        );

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        AddUpdateOptions(services, configuration);
        AddEntityStateUpdateOptions(services, configuration);
        AddNetworkOptions(services, configuration);
        AddExerciseOptions(services, configuration);
        AddParallelismOptions(services, configuration);
    }

    private static void AddUpdateOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<UpdateOptions>()
            .Bind(configuration.GetSection(UpdateOptions.Section))
            .Validate(
                options => options.Frequency > 0,
                $"{UpdateOptions.Section}.Frequency must be greater than zero"
            )
            .Validate(
                options => options.MaxDegreeOfParallelism is null or > 0,
                $"{UpdateOptions.Section}.MaxDegreeOfParallelism must be greater than zero if supplied"
            )
            .ValidateOnStart();
    }

    private static void AddEntityStateUpdateOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EntityStateUpdateOptions>()
            .Bind(configuration.GetSection(EntityStateUpdateOptions.Section))
            .Validate(
                options => options.HeartbeatInterval > 0,
                $"{EntityStateUpdateOptions.Section}.HeartbeatInterval must be greater than zero"
            )
            .Validate(
                options => options.MinimumInterval > 0,
                $"{EntityStateUpdateOptions.Section}.MinimumInterval must be greater than zero"
            )
            .ValidateOnStart();
    }

    private static void AddNetworkOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<NetworkOptions>()
            .Bind(configuration.GetSection(NetworkOptions.Section))
            .Validate(
                options => !string.IsNullOrEmpty(options.Hostname),
                $"{NetworkOptions.Section}.Hostname mustn't be null or empty"
            )
            .Validate(
                options => options.Port > 0,  // TODO: this could be more strict
                $"{NetworkOptions.Section}.Port must be greater than zero"
            )
            .ValidateOnStart();
    }

    private static void AddExerciseOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ExerciseOptions>()
            .Bind(configuration.GetSection(ExerciseOptions.Section));
    }

    private static void AddParallelismOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ParallelismOptions>()
            .Bind(configuration.GetSection(ParallelismOptions.Section))
            .Validate(
                options => options.MaxDegree > 0,
                $"{ParallelismOptions.Section}.MaxDegree must be greater than zero"
            )
            .ValidateOnStart();
    }
}
