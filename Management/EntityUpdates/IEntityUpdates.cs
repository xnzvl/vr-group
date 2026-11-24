using Model.Entities;

namespace Management.EntityUpdates;

public interface IEntityUpdates
{
    public void IssueEntityUpdate(EntityWithMetaData entityData);
    public EntityUpdatesSummary Summarize();
}