namespace Management.EntityUpdates;

public record EntityUpdatesSummary
{
    public required ICollection<EntityUpdate> NewEntities { get; init; }
    public required ICollection<EntityUpdate> ActiveEntities { get; init; }
    public required ICollection<EntityUpdate> DeactivatedEntities { get; init; }
    public required ICollection<EntityUpdate> LostEntities { get; init; }
}