using Net.Protocols.SSP;

namespace Management.Displays;

public interface IDisplay
{
    public Task StartAsync(CancellationToken ct);
    public void UpdateEntity(EntityStateUpdate esu);
}