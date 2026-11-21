namespace Simulator.Configurations;

public record ParallelismConfiguration
{
    public const string Section = "Parallelism";

    public int MaxDegree { get; init; } = Environment.ProcessorCount;
}