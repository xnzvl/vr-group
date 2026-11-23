using Net.Protocols.SSP;

namespace Management.EntityStorages;

public interface IEntityRecords
{
    public void UpdateEntity(EntityStateUpdate esu);
    public EntityRecordsSummary Summarize();
}