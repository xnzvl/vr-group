using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Simulator.Options;

namespace Simulator;

class Program
{
    private static void Main()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        services.AddSingleton<Simulation>();
        services.AddSingleton<SimulationObserver>();
        services.AddSingleton<Application>();

        using var serviceProvider = services.BuildServiceProvider();

        serviceProvider.GetService<Application>()?.Start();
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
}
