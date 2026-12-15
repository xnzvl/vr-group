namespace Simulator.Options;

public record SimulationHostOptions
{
    public const string Section = "SimulationHost";

    public uint Id { get; init; }
}