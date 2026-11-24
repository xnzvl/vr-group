using System.ComponentModel;
using Management.Configurations;
using Microsoft.Extensions.Options;
using Model;
using Model.Entities;

namespace Management.EntityUpdates.Impl;

public class InMemoryEntityUpdates
    : IEntityUpdates
{
    private readonly Dictionary<(uint, uint), EntityUpdate> _entities = new();

    private readonly Lock _storageLock = new();
    private readonly int _keepAlivePeriod;    

    public InMemoryEntityUpdates(IOptions<EntityRecordsConfiguration> configuration)
    {
        _keepAlivePeriod = configuration.Value.KeepAlivePeriod;
    }

    public void IssueEntityUpdate(EntityWithMetaData entityData)
    {
        var now = DateTime.UtcNow;
        var entity = entityData.Entity;

        var id = (entityData.MetaData.HostId, entity.Id);

        lock (_storageLock)  // TODO: refactor
        {
            var contained = _entities.ContainsKey(id);

            if (entity.Activity == Activity.Deactivated)
            {
                if (contained)
                {
                    _entities[id] = new EntityUpdate
                    {
                        Entity = entity,
                        HostId = entityData.MetaData.HostId,
                        Issued = now,
                        State = EntityUpdateState.Deactivated
                    };
                }
            }

            if (entity.Activity == Activity.Active)
            {
                if (contained)
                {
                    _entities[id] = new EntityUpdate
                    {
                        Entity = entity,
                        HostId = entityData.MetaData.HostId,
                        Issued = now,
                        State = EntityUpdateState.Active
                    };
                }
                else 
                {
                    _entities.TryAdd(
                        id, new EntityUpdate
                        {
                            Entity = entity,
                            HostId = entityData.MetaData.HostId,
                            Issued = now,
                            State = EntityUpdateState.New,
                        }
                    );
                }
            }
        }
    }

    public EntityUpdatesSummary Summarize()
    {
        var newEntities = new List<EntityUpdate>();
        var knownEntities = new List<EntityUpdate>();
        var deactivatedEntities = new List<EntityUpdate>();
        var lostEntities = new List<EntityUpdate>();

        lock (_storageLock)
        {
            foreach (var (id, entityUpdate) in _entities)  // TODO: finish
            {
                switch (entityUpdate.State)
                {
                    case EntityUpdateState.New:
                        newEntities.Add(entityUpdate);
                        entityUpdate.State = EntityUpdateState.New;
                        break;
                    case EntityUpdateState.Active:
                        knownEntities.Add(entityUpdate);
                        break;
                    case EntityUpdateState.Deactivated:
                        deactivatedEntities.Add(entityUpdate);
                        _entities.Remove(id);
                        break;
                    case EntityUpdateState.Lost:
                        throw new NotImplementedException();
                    default:
                        throw new InvalidEnumArgumentException();
                }
            }
        }

        return new EntityUpdatesSummary
        {
            NewEntities = newEntities,
            ActiveEntities = knownEntities,
            DeactivatedEntities = deactivatedEntities,
            LostEntities = lostEntities
        };
    }
}