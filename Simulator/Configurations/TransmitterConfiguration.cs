namespace Simulator.Configurations;

public record TransmitterConfiguration
{
    public const string Section = "Transmitter";

    public required string Hostname { get; init; }
    public int Port { get; init; } = 30000;
}