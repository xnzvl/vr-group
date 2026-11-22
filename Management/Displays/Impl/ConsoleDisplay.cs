using Management.Configurations;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace Management.Displays.Impl;

public class ConsoleDisplay
    : IDisplay
{
    private readonly DisplayConfiguration _displayConfiguration;
    private readonly ReceiverConfiguration _receiverConfiguration;

    public ConsoleDisplay(
            IOptions<DisplayConfiguration> displayConfiguration,
            IOptions<ReceiverConfiguration> receiverConfiguration
    ) {
        _displayConfiguration = displayConfiguration.Value;
        _receiverConfiguration = receiverConfiguration.Value;
    }

    public Task StartAsync(CancellationToken ct)
    {
        Console.WriteLine($"\nListening on {_receiverConfiguration.Host}:{_receiverConfiguration.Port}");
        Console.WriteLine($"Exercise ID: {_receiverConfiguration.ExerciseId}\n");

        return Task.CompletedTask;
    }

    public void UpdateEntity(EntityStateUpdate esu)
    {
        Console.WriteLine(
            $"ID: {esu.EntityId.SimhostNumber}/{esu.EntityId.EntityNumber}, " +
            $"MARKING: {esu.Marking}, " +
            $"POS: ({Math.Round(esu.EntityPosition.X, 2)}, {Math.Round(esu.EntityPosition.Y, 2)}, {Math.Round(esu.EntityPosition.Z, 2)}), " +
            $"VEL: ({Math.Round(esu.EntityVelocity.X, 2)}, {Math.Round(esu.EntityVelocity.Y, 2)}, {Math.Round(esu.EntityVelocity.Z, 2)})"
        );
    }
}