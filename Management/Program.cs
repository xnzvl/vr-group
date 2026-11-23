using System.CommandLine;
using Management.Configurations;
using Management.Displays;
using Management.Displays.Impl;
using Management.EntityRecords;
using Management.EntityRecords.Impl;
using Management.Receivers;
using Management.Receivers.Impl;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Management;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        var rootCommand = new RootCommand(
            "Management application that listens for UDP SSP Protocol Units messages over UDP\n" +
            "on specified network interface/address and port, writing to console\n" +
            "currently simulated entities on the network and on the specified exercise."
        ) {
            TreatUnmatchedTokensAsErrors = true
        };

        var hostArgument = new Argument<string>("hostname")
        {
            Arity = ArgumentArity.ExactlyOne,
            Description = "Hostname (interface/address)"
        };
        rootCommand.Add(hostArgument);

        var portArgument = new Argument<int>("port")
        {
            Arity = ArgumentArity.ExactlyOne,
            Description = "Port number"
        };
        rootCommand.Add(portArgument);

        var exerciseArgument = new Option<uint>("--exercise")
        {
            Arity = ArgumentArity.ExactlyOne,
            DefaultValueFactory = _ => 0,
            Description = "Exercise ID"
        };
        rootCommand.Add(exerciseArgument);

        rootCommand.SetAction(
            parseResult => SetUpApplication(
                parseResult.GetRequiredValue(hostArgument),
                parseResult.GetValue(portArgument),
                parseResult.GetValue(exerciseArgument)
            )
        );

        var parseResult = rootCommand.Parse(args);
        await parseResult.InvokeAsync();
    }

    private static async Task SetUpApplication(string hostname, int port, uint exerciseId)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        ManuallyAddReceiverConfiguration(services, hostname, port, exerciseId);

        services.AddSingleton<IReceiver, UdpReceiver>();
        services.AddSingleton<IDisplay, ConsoleDisplay>();
        services.AddSingleton<IEntityRecords, InMemoryEntityRecords>();
        services.AddSingleton<Application>();

        await using var serviceProvider = services.BuildServiceProvider();
        await serviceProvider.GetService<Application>()!.Start();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        AddDisplayConfiguration(services, configuration);
        AddEntityStoreConfiguration(services, configuration);
    }

    private static void ManuallyAddReceiverConfiguration(
            IServiceCollection services,
            string hostname,
            int port,
            uint exerciseId
    ) {
        var receiverOptions = Options.Create(
            new ReceiverConfiguration
            {
                Host =  hostname,
                Port = port,
                ExerciseId = exerciseId
            }
        );

        services.AddSingleton(receiverOptions);
    }

    private static void AddDisplayConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DisplayConfiguration>()
            .Bind(configuration.GetSection(DisplayConfiguration.Section))
            .Validate(
                options => options.RefreshInterval > 0,
                $"{DisplayConfiguration.Section}.RefreshInterval must be greater than 0"
            )
            .ValidateOnStart();
    }

    private static void AddEntityStoreConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EntityRecordsConfiguration>()
            .Bind(configuration.GetSection(EntityRecordsConfiguration.Section))
            .Validate(
                options => options.KeepAlivePeriod > 0,
                $"{EntityRecordsConfiguration.Section}.KeepAlivePeriod must be greater than 0"
            )
            .ValidateOnStart();
    }
}
