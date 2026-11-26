namespace Simulator.Configurations;

public record SimulationHostOptions
{
    public const string Section = "SimulationHost";

    public uint Id { get; init; }
}