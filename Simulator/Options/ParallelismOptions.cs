namespace Simulator.Options;

public record ParallelismOptions
{
    public const string Section = "Parallelism";

    public int MaxDegree { get; init; } = Environment.ProcessorCount;
}