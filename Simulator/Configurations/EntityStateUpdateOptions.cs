namespace Simulator.Configurations;

public record EntityStateUpdateOptions
{
    public const string Section = "ESU";

    public int HeartbeatInterval { get; init; }
    public int MinimumInterval { get; init; }
}