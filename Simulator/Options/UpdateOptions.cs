namespace Simulator.Options;

public record UpdateOptions
{
    public const string Section = "Update";

    public int Frequency { get; init; }
}