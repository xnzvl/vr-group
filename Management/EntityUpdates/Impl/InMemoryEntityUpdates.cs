using System.ComponentModel;
using System.Diagnostics;
using Management.Configurations;
using Microsoft.Extensions.Options;
using Model.Entities;
using Activity = Model.Activity;

namespace Management.EntityUpdates.Impl;

public class InMemoryEntityUpdates
    : IEntityUpdates
{
    private readonly Dictionary<(uint, uint), EntityUpdate> _entities = new();

    private readonly Lock _updatesLock = new();
    private readonly int _keepAlivePeriod;    

    public InMemoryEntityUpdates(IOptions<EntityRecordsConfiguration> configuration)
    {
        _keepAlivePeriod = configuration.Value.KeepAlivePeriod;
    }

    public void IssueEntityUpdate(EntityWithMetaData entityData)
    {
        var now = DateTime.UtcNow;

        var entity = entityData.Entity;
        var hostId = entityData.MetaData.HostId;

        var newUpdate = new EntityUpdate
        {
            Entity = entity,
            HostId = hostId,
            State = EntityUpdateState.Unspecified,
            Issued = now
        };

        StoreEntityUpdate((hostId, entity.Id), newUpdate);
    }

    private void StoreEntityUpdate((uint, uint) id, EntityUpdate update)
    {
        lock (_updatesLock)
        {
            _entities.TryGetValue(id, out var oldValue);

            if (oldValue is null || oldValue.State == EntityUpdateState.New)
            {
                if (update.Entity.Activity == Activity.Deactivated)
                {
                    return;
                }
                update.State = EntityUpdateState.New;
            }
            else
            {
                if (update.Entity.Activity == Activity.Deactivated)
                {
                    update.State = EntityUpdateState.Deactivated;
                }
                else
                {
                    if (oldValue.State == EntityUpdateState.Deactivated)
                    {
                        return;
                    }
                    update.State = EntityUpdateState.Active;
                }
            }

            _entities[id] = update;
        }
    }

    public EntityUpdatesSummary Summarize()
    {
        var now = DateTime.UtcNow;
        var summary = new EntityUpdatesSummary
        {
            NewEntities = new List<EntityUpdate>(),
            ActiveEntities = new List<EntityUpdate>(),
            DeactivatedEntities = new List<EntityUpdate>(),
            LostEntities = new List<EntityUpdate>()
        };

        lock (_updatesLock)
        {
            foreach (var update in _entities.Values)
            {
                SummarizationIteration(now, summary, update);
            }

            foreach (var update in summary.DeactivatedEntities)
            {
                _entities.Remove((update.HostId, update.Entity.Id));
            }

            foreach (var update in summary.LostEntities)
            {
                _entities.Remove((update.HostId, update.Entity.Id));
            }
        }

        return summary;
    }

    private void SummarizationIteration(DateTime now, EntityUpdatesSummary summary, EntityUpdate entityUpdate)
    {
        var sinceLastUpdate = now - entityUpdate.Issued;
        if (sinceLastUpdate.TotalSeconds >= _keepAlivePeriod)
        {
            summary.LostEntities.Add(entityUpdate);
            return;
        }

        switch (entityUpdate.State)
        {
            case EntityUpdateState.Unspecified:
                throw new UnreachableException();
            case EntityUpdateState.New:
                summary.NewEntities.Add(entityUpdate);
                entityUpdate.State = EntityUpdateState.Active;
                break;
            case EntityUpdateState.Active:
                summary.ActiveEntities.Add(entityUpdate);
                break;
            case EntityUpdateState.Deactivated:
                summary.DeactivatedEntities.Add(entityUpdate);
                break;
            default:
                throw new InvalidEnumArgumentException();
        }
    }
}