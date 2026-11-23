using Net.Protocols.SSP;

namespace Management.EntityStorages;

public record EntityStorageSummary
{
    public required IEnumerable<EntityStateUpdate> NewEntities { get; init; }
    public required IEnumerable<EntityStateUpdate> KnownEntities { get; init; }
    public required IEnumerable<EntityStateUpdate> DeactivatedEntities { get; init; }
    public required IEnumerable<EntityStateUpdate> LostEntities { get; init; }
}