namespace Simulator.Options;

public record NetworkOptions
{
    public const string Section = "Network";

    public required string Hostname { get; init; }
    public int Port { get; init; } = 30000;
}