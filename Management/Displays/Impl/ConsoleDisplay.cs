using Management.Configurations;
using Management.EntityStorages;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace Management.Displays.Impl;

public class ConsoleDisplay
    : IDisplay
{
    private readonly IEntityRecords _entityRecords;
    private readonly ReceiverConfiguration _receiverConfiguration;
    private readonly TimeSpan _refreshInterval;

    public ConsoleDisplay(
            IOptions<DisplayConfiguration> displayConfiguration,
            IOptions<ReceiverConfiguration> receiverConfiguration,
            IEntityRecords entityRecords
    ) {
        _entityRecords = entityRecords;
        _receiverConfiguration = receiverConfiguration.Value;
        _refreshInterval = TimeSpan.FromSeconds(displayConfiguration.Value.RefreshInterval);
    }

    public async Task StartAsync(CancellationToken ct)
    {
        Console.WriteLine($"\nListening on {_receiverConfiguration.Host}:{_receiverConfiguration.Port}");
        Console.WriteLine($"Exercise ID: {_receiverConfiguration.ExerciseId}");

        while (!ct.IsCancellationRequested)
        {
            var summary = _entityRecords.Summarize();

            Console.WriteLine("\nNEW");
            foreach (var esu in summary.NewEntities)
            {
                WriteEntity(esu);
            }

            Console.WriteLine("\nKNOWN");
            foreach (var esu in summary.KnownEntities)
            {
                WriteEntity(esu);
            }

            Console.WriteLine("\nDEACTIVATED");
            foreach (var esu in summary.DeactivatedEntities)
            {
                WriteEntity(esu);
            }

            Console.WriteLine("\nLOST");
            foreach (var esu in summary.LostEntities)
            {
                WriteEntity(esu);
            }

            await Task.Delay(_refreshInterval, ct);
        }
    }

    private static void WriteEntity(EntityStateUpdate esu)
    {
        Console.WriteLine(
            $"ID: {esu.EntityId.SimhostNumber}/{esu.EntityId.EntityNumber}, " +
            $"MARKING: {esu.Marking}, " +
            $"POS: ({Math.Round(esu.EntityPosition.X, 2)}, {Math.Round(esu.EntityPosition.Y, 2)}, {Math.Round(esu.EntityPosition.Z, 2)}), " +
            $"VEL: ({Math.Round(esu.EntityVelocity.X, 2)}, {Math.Round(esu.EntityVelocity.Y, 2)}, {Math.Round(esu.EntityVelocity.Z, 2)})"
        );
    }
}