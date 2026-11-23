using System.ComponentModel;
using Management.Configurations;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace Management.EntityStorages.Impl;

public class EntityStorage
    : IEntityStorage
{
    private readonly Dictionary<(uint, uint), (EntityStateUpdate, EntityStorageState, DateTime)> _entities = new();

    private readonly Lock _storageLock = new();
    private readonly int _keepAlivePeriod;    

    public EntityStorage(IOptions<EntityStoreConfiguration> configuration)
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
                    _entities[id] = (esu, EntityStorageState.Deactivated, now);
                }
            }

            if (esu.IsActive == EntityIsActive.EntityIsActiveActive)
            {
                if (contained)
                {
                    _entities[id] = (esu, EntityStorageState.Known, now);
                }
                else 
                {
                    _entities.TryAdd(id, (esu, EntityStorageState.New, now));
                }
            }
        }
    }

    public EntityStorageSummary Summarize()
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
                    case EntityStorageState.New:
                        newEntities.Add(esu);
                        _entities[id] = (esu, EntityStorageState.Known, lastUpdate);
                        break;
                    case EntityStorageState.Known:
                        knownEntities.Add(esu);
                        break;
                    case EntityStorageState.Deactivated:
                        deactivatedEntities.Add(esu);
                        _entities.Remove(id);
                        break;
                    case EntityStorageState.Lost:
                        lostEntities.Add(esu);
                        _entities.Remove(id);
                        break;
                    default:
                        throw new InvalidEnumArgumentException();
                }
            }
        }

        return new EntityStorageSummary
        {
            NewEntities = newEntities,
            KnownEntities = knownEntities,
            DeactivatedEntities = deactivatedEntities,
            LostEntities = lostEntities
        };
    }
}