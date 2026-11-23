using Net.Protocols.SSP;

namespace Management.EntityStorages;

public interface IEntityStorage
{
    public void UpdateEntity(EntityStateUpdate esu);
    public EntityStorageSummary Summarize();
}