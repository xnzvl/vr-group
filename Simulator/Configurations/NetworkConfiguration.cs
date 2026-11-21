namespace Simulator.Configurations;

public record NetworkConfiguration
{
    public const string Section = "Network";

    public required string Hostname { get; init; }
    public int Port { get; init; } = 30000;
}