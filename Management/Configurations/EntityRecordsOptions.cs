namespace Management.Configurations;

public record EntityRecordsOptions
{
    public const string Section = "EntityRecords";

    public int KeepAlivePeriod { get; init; }
}