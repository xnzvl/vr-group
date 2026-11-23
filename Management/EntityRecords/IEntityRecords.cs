using Net.Protocols.SSP;

namespace Management.EntityRecords;

public interface IEntityRecords
{
    public void UpdateEntity(EntityStateUpdate esu);
    public EntityRecordsSummary Summarize();
}