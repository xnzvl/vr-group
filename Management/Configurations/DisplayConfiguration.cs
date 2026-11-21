namespace Management.Configurations;

public record DisplayConfiguration
{
    public const string Section = "Display";

    public uint RefreshInterval { get; init; }
}