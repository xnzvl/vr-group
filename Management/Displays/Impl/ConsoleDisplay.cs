using Management.Configurations;
using Management.EntityStorages;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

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

    private static void WriteSummary(EntityRecordsSummary summary)
    {
        if (summary.NewEntities.Count > 0)
        {
            WriteSection("NEW", summary.NewEntities);
        }

        WriteSection("ACTIVE", summary.KnownEntities);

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

    private static void WriteSection(string sectionName, ICollection<EntityStateUpdate> esuCollection)
    {
        Console.ForegroundColor = SecondaryColor;
        Console.WriteLine($"{Indent(1)}{sectionName}");
        Console.ResetColor();

        if (esuCollection.Count > 0)
        {
            foreach (var esu in esuCollection)
            {
                WriteEntity(esu);
            }
        }
        else
        {
            Console.ForegroundColor = LowlightColor;
            Console.WriteLine($"{Indent(2)}No data.");
            Console.ResetColor();
        }
    }

    private static void WriteEntity(EntityStateUpdate esu)
    {
        Console.Write($"{Indent(2)}ID: ");
        Console.ForegroundColor = HighlightColor;
        Console.Write(esu.EntityId.SimhostNumber);
        Console.ResetColor();
        Console.Write("/");
        Console.ForegroundColor = HighlightColor;
        Console.Write(esu.EntityId.EntityNumber);
        Console.ResetColor();

        Console.Write(", MARKING: ");
        Console.ForegroundColor = HighlightColor;
        Console.Write(esu.Marking);
        Console.ResetColor();

        Console.Write(", POS: ");
        Console.ForegroundColor = HighlightColor;
        WriteVector(esu.EntityPosition);
        Console.ResetColor();

        Console.Write(", VEL: ");
        Console.ForegroundColor = HighlightColor;
        WriteVector(esu.EntityVelocity);
        Console.ResetColor();

        Console.WriteLine();
    }

    private static void WriteVector(VectorRecord vector)
    {
        Console.Write(
            $"({Math.Round(vector.X, VectorDecimalDigits)}," +
            $" {Math.Round(vector.Y, VectorDecimalDigits)}," +
            $" {Math.Round(vector.Z, VectorDecimalDigits)})"
        );
    }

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
        WriteDisplayInfo();

        while (!ct.IsCancellationRequested)
        {
            var now = DateTime.Now;
            var summary = _entityRecords.Summarize();

            Console.ForegroundColor = PrimaryColor;
            Console.WriteLine($"TIME: {now.Hour}:{now.Minute}:{now.Second}.{now.Millisecond}");
            Console.ResetColor();

            WriteSummary(summary);

            await Task.Delay(_refreshInterval, ct);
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