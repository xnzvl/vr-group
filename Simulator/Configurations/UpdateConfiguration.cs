namespace Simulator.Configurations;

public record UpdateConfiguration
{
    public const string Section = "Update";

    public int Frequency { get; init; }
    public int? MaxDegreeOfParallelism { get; init; }
}