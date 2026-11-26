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

    private static string FormatTime(DateTime dateTime)
    {
        return $"{dateTime.Hour:00}:{dateTime.Minute:00}:{dateTime.Second:00}.{dateTime.Millisecond:000}";
    }

    private static string FormatVector(Vector3D vector)
    {
        return $"({vector.X:0.00}, {vector.Y:0.00}, {vector.Z:0.00})";
    }

    private static void DisplayKeyValuePair(string key, string value)
    {
        Console.Write(key);
        Console.ForegroundColor = HighlightColor;
        Console.Write(value);
        Console.ResetColor();
    }

    private static void DisplaySummary(EntityUpdatesSummary summary)
    {
        if (summary.NewEntities.Count > 0)
        {
            DisplaySection("NEW", summary.NewEntities);
        }

        DisplaySection("ACTIVE", summary.ActiveEntities);

        if (summary.DeactivatedEntities.Count > 0)
        {
            DisplaySection("DEACTIVATED", summary.DeactivatedEntities);
        }
        if (summary.LostEntities.Count > 0)
        {
            DisplaySection("LOST", summary.LostEntities);
        }

        Console.WriteLine();
    }

    private static void DisplaySection(string sectionName, ICollection<EntityUpdate> updatesCollection)
    {
        Console.ForegroundColor = SecondaryColor;
        Console.WriteLine($"{Indent(1)}{sectionName}");
        Console.ResetColor();

        if (updatesCollection.Count > 0)
        {
            foreach (var update in updatesCollection)
            {
                DisplayEntityUpdate(update);
            }
        }
        else
        {
            Console.ForegroundColor = LowlightColor;
            Console.WriteLine($"{Indent(2)}No data.");
            Console.ResetColor();
        }
    }

    private static void DisplayEntityUpdate(EntityUpdate entityUpdate)
    {
        var entity = entityUpdate.Entity;

        DisplayKeyValuePair($"{Indent(2)}[", FormatTime(entityUpdate.Issued));

        DisplayKeyValuePair("] ID: ", entityUpdate.HostId.ToString());
        DisplayKeyValuePair("/", entity.Id.ToString());
        DisplayKeyValuePair(":", entity.Marking);

        DisplayKeyValuePair(", IS: ", entity.Activity.ToString());
        DisplayKeyValuePair(" and ", entity.StateOfMotion.ToString());

        DisplayKeyValuePair(", POS: ", FormatVector(entity.Position));
        DisplayKeyValuePair(", VEL: ", FormatVector(entity.Velocity));

        Console.WriteLine();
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
                Console.WriteLine($"TIME: {FormatTime(now)}");
                Console.ResetColor();

                DisplaySummary(summary);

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