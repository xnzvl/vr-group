using Net.Protocols.SSP;

namespace Management.EntityRecords;

public record EntityRecordsSummary
{
    public required ICollection<EntityStateUpdate> NewEntities { get; init; }
    public required ICollection<EntityStateUpdate> KnownEntities { get; init; }
    public required ICollection<EntityStateUpdate> DeactivatedEntities { get; init; }
    public required ICollection<EntityStateUpdate> LostEntities { get; init; }
}