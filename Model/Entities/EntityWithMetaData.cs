namespace Model.Entities;

public record EntityWithMetaData
{
    public required Entity Entity { get; init; }
    public required EntityMetaData MetaData { get; init; }
}