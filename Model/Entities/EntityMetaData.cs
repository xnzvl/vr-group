namespace Model.Entities;

public record EntityMetaData
{
    public required uint HostId { get; init; }
    public required uint ExerciseId { get; init; }
}