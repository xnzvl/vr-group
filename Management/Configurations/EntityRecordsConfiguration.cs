namespace Management.Configurations;

public record EntityRecordsConfiguration
{
    public const string Section = "EntityRecords";

    public int KeepAlivePeriod { get; init; }
}