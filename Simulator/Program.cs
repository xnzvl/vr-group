using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Simulator.Configurations;
using Simulator.Observers;
using Simulator.Observers.Impl;
using Simulator.Simulations;
using Simulator.Simulations.Impl;
using Simulator.Transmitters;
using Simulator.Transmitters.Impl;

namespace Simulator;

internal static class Program
{
    private static async Task Main()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        services.AddSingleton<ITransmitter, UdpClientTransmitter>();
        services.AddSingleton<ISimulation, SimpleSimulation>();
        services.AddSingleton<IObserver, SimpleObserver>();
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

        AddUpdateConfiguration(services, configuration);
        AddEntityStateUpdateConfiguration(services, configuration);
        AddTransmitterConfiguration(services, configuration);
        AddSimulationHostConfiguration(services, configuration);
        AddExerciseConfiguration(services, configuration);
        AddParallelismConfiguration(services, configuration);
    }

    private static void AddUpdateConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<UpdateConfiguration>()
            .Bind(configuration.GetSection(UpdateConfiguration.Section))
            .Validate(
                options => options.Frequency > 0,
                $"{UpdateConfiguration.Section}.Frequency must be greater than zero"
            )
            .ValidateOnStart();
    }

    private static void AddEntityStateUpdateConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EntityStateUpdateConfiguration>()
            .Bind(configuration.GetSection(EntityStateUpdateConfiguration.Section))
            .Validate(
                options => options.HeartbeatInterval > 0,
                $"{EntityStateUpdateConfiguration.Section}.HeartbeatInterval must be greater than zero"
            )
            .Validate(
                options => options.MinimumInterval > 0,
                $"{EntityStateUpdateConfiguration.Section}.MinimumInterval must be greater than zero"
            )
            .ValidateOnStart();
    }

    private static void AddSimulationHostConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SimulationHostConfiguration>()
            .Bind(configuration.GetSection(SimulationHostConfiguration.Section));
    }

    private static void AddTransmitterConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<TransmitterConfiguration>()
            .Bind(configuration.GetSection(TransmitterConfiguration.Section))
            .Validate(
                options => !string.IsNullOrEmpty(options.Hostname),
                $"{TransmitterConfiguration.Section}.Hostname mustn't be null or empty"
            )
            .Validate(
                options => options.Port > 0,  // TODO: this could be more strict of course
                $"{TransmitterConfiguration.Section}.Port must be greater than zero"
            )
            .ValidateOnStart();
    }

    private static void AddExerciseConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ExerciseConfiguration>()
            .Bind(configuration.GetSection(ExerciseConfiguration.Section));
    }

    private static void AddParallelismConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ParallelismConfiguration>()
            .Bind(configuration.GetSection(ParallelismConfiguration.Section))
            .Validate(
                options => options.MaxDegree > 0,
                $"{ParallelismConfiguration.Section}.MaxDegree must be greater than zero"
            )
            .ValidateOnStart();
    }
}
