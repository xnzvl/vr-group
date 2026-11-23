namespace Management.Configurations;

public record DisplayConfiguration
{
    public const string Section = "Display";

    public int RefreshInterval { get; init; }
}