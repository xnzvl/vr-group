using Management.Configurations;
using Management.EntityUpdates;
using Microsoft.Extensions.Options;
using Model;

namespace Management.Displays.Impl;

public class ConsoleDisplay
    : IDisplay
{
    private const ConsoleColor InfoPrimaryColor = ConsoleColor.DarkYellow;
    private const ConsoleColor InfoSecondaryColor = ConsoleColor.Yellow;

    private const ConsoleColor PrimaryColor = ConsoleColor.DarkBlue;
    private const ConsoleColor SecondaryColor = ConsoleColor.Blue;

    private const ConsoleColor HighlightColor = ConsoleColor.Yellow;
    private const ConsoleColor LowlightColor = ConsoleColor.DarkGray;

    private const int VectorDecimalDigits = 2;

    private static string Indent(int level)
    {
        return new string(' ', level * 2);
    }

    private static void WriteSummary(EntityUpdatesSummary summary)
    {
        if (summary.NewEntities.Count > 0)
        {
            WriteSection("NEW", summary.NewEntities);
        }

        WriteSection("ACTIVE", summary.ActiveEntities);

        if (summary.DeactivatedEntities.Count > 0)
        {
            WriteSection("DEACTIVATED", summary.DeactivatedEntities);
        }
        if (summary.LostEntities.Count > 0)
        {
            WriteSection("LOST", summary.LostEntities);
        }

        Console.WriteLine();
    }

    private static void WriteSection(string sectionName, ICollection<EntityUpdate> updatesCollection)
    {
        Console.ForegroundColor = SecondaryColor;
        Console.WriteLine($"{Indent(1)}{sectionName}");
        Console.ResetColor();

        if (updatesCollection.Count > 0)
        {
            foreach (var update in updatesCollection)
            {
                WriteEntityUpdate(update);
            }
        }
        else
        {
            Console.ForegroundColor = LowlightColor;
            Console.WriteLine($"{Indent(2)}No data.");
            Console.ResetColor();
        }
    }

    private static void WriteEntityUpdate(EntityUpdate entityUpdate)
    {
        var entity = entityUpdate.Entity;

        Console.Write($"{Indent(2)}ID: ");
        Console.ForegroundColor = HighlightColor;
        Console.Write(entityUpdate.HostId);
        Console.ResetColor();
        Console.Write("/");
        Console.ForegroundColor = HighlightColor;
        Console.Write(entity.Id);
        Console.ResetColor();

        Console.Write(", MARKING: ");
        Console.ForegroundColor = HighlightColor;
        Console.Write(entity.Marking);
        Console.ResetColor();

        Console.Write(", POS: ");
        Console.ForegroundColor = HighlightColor;
        WriteVector(entity.Position);
        Console.ResetColor();

        Console.Write(", VEL: ");
        Console.ForegroundColor = HighlightColor;
        WriteVector(entity.Velocity);
        Console.ResetColor();

        Console.WriteLine();
    }

    private static void WriteVector(Vector3D vector)
    {
        Console.Write(
            $"({Math.Round(vector.X, VectorDecimalDigits)}," +
            $" {Math.Round(vector.Y, VectorDecimalDigits)}," +
            $" {Math.Round(vector.Z, VectorDecimalDigits)})"
        );
    }

    private readonly IEntityUpdates _entityUpdates;
    private readonly ReceiverConfiguration _receiverConfiguration;
    private readonly TimeSpan _refreshInterval;

    public ConsoleDisplay(
            IOptions<DisplayConfiguration> displayConfiguration,
            IOptions<ReceiverConfiguration> receiverConfiguration,
            IEntityUpdates entityUpdates
    ) {
        _entityUpdates = entityUpdates;
        _receiverConfiguration = receiverConfiguration.Value;
        _refreshInterval = TimeSpan.FromSeconds(displayConfiguration.Value.RefreshInterval);
    }

    public async Task StartAsync(CancellationToken ct)
    {
        WriteDisplayInfo();

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var summary = _entityUpdates.Summarize();

                Console.ForegroundColor = PrimaryColor;
                Console.WriteLine($"TIME: {now.Hour}:{now.Minute}:{now.Second}.{now.Millisecond}");
                Console.ResetColor();

                WriteSummary(summary);

                await Task.Delay(_refreshInterval, ct);
            }
        }
        catch (OperationCanceledException)
        {
            /* Swallowing the exception on purpose. */
        }
    }

    private void WriteDisplayInfo()
    {
        Console.ForegroundColor = InfoPrimaryColor;
        Console.Write("\nListening on ");
        Console.ForegroundColor = InfoSecondaryColor;
        Console.Write($"{_receiverConfiguration.Host}");
        Console.ForegroundColor = InfoPrimaryColor;
        Console.Write(":");
        Console.ForegroundColor = InfoSecondaryColor;
        Console.WriteLine($"{_receiverConfiguration.Port}");
        Console.ForegroundColor = InfoPrimaryColor;

        Console.Write("Exercise ID: ");
        Console.ForegroundColor = InfoSecondaryColor;
        Console.WriteLine(_receiverConfiguration.ExerciseId);
        Console.WriteLine();

        Console.ResetColor();
    }
}