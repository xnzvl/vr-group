namespace Management.Configurations;

public record EntityStoreConfiguration
{
    public const string Section = "EntityStorage";

    public int KeepAlivePeriod { get; init; }
}