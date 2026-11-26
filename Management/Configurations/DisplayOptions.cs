namespace Management.Configurations;

public record DisplayOptions
{
    public const string Section = "Display";

    public int RefreshInterval { get; init; }
}