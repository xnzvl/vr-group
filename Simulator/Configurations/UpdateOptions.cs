namespace Simulator.Configurations;

public record UpdateOptions
{
    public const string Section = "Update";

    public int Frequency { get; init; }
}