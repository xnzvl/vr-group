using System.ComponentModel;
using Management.Configurations;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace Management.EntityRecords.Impl;

public class InMemoryEntityRecords
    : IEntityRecords
{
    private readonly Dictionary<(uint, uint), (EntityStateUpdate, EntityRecordsState, DateTime)> _entities = new();

    private readonly Lock _storageLock = new();
    private readonly int _keepAlivePeriod;    

    public InMemoryEntityRecords(IOptions<EntityRecordsConfiguration> configuration)
    {
        _keepAlivePeriod = configuration.Value.KeepAlivePeriod;
    }

    public void UpdateEntity(EntityStateUpdate esu)
    {
        var now = DateTime.UtcNow;
        var id = (esu.EntityId.SimhostNumber, esu.EntityId.EntityNumber);

        lock (_storageLock)  // TODO: refactor
        {
            var contained = _entities.ContainsKey(id);

            if (esu.IsActive == EntityIsActive.EntityIsActiveDeactivated)
            {
                if (contained)
                {
                    _entities[id] = (esu, EntityRecordsState.Deactivated, now);
                }
            }

            if (esu.IsActive == EntityIsActive.EntityIsActiveActive)
            {
                if (contained)
                {
                    _entities[id] = (esu, EntityRecordsState.Known, now);
                }
                else 
                {
                    _entities.TryAdd(id, (esu, EntityRecordsState.New, now));
                }
            }
        }
    }

    public EntityRecordsSummary Summarize()
    {
        var newEntities = new List<EntityStateUpdate>();
        var knownEntities = new List<EntityStateUpdate>();
        var deactivatedEntities = new List<EntityStateUpdate>();
        var lostEntities = new List<EntityStateUpdate>();

        lock (_storageLock)
        {
            foreach (var (id, (esu, state, lastUpdate)) in _entities)
            {
                switch (state)
                {
                    case EntityRecordsState.New:
                        newEntities.Add(esu);
                        _entities[id] = (esu, EntityRecordsState.Known, lastUpdate);
                        break;
                    case EntityRecordsState.Known:
                        knownEntities.Add(esu);
                        break;
                    case EntityRecordsState.Deactivated:
                        deactivatedEntities.Add(esu);
                        _entities.Remove(id);
                        break;
                    case EntityRecordsState.Lost:
                        throw new NotImplementedException();
                    default:
                        throw new InvalidEnumArgumentException();
                }
            }
        }

        return new EntityRecordsSummary
        {
            NewEntities = newEntities,
            KnownEntities = knownEntities,
            DeactivatedEntities = deactivatedEntities,
            LostEntities = lostEntities
        };
    }
}