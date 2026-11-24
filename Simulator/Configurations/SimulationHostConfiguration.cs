namespace Simulator.Configurations;

public record SimulationHostConfiguration
{
    public const string Section = "SimulationHost";

    public uint Id { get; init; }
}