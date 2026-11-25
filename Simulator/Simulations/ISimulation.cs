using Simulator.Entities;

namespace Simulator.Simulations;

public interface ISimulation
{
    public delegate Task EventTaskHandler<in TEventArgs>(object sender, TEventArgs e);

    public event EventTaskHandler<SimulationEntity>? EntityAdded;
    public event EventTaskHandler<SimulationEntity>? EntityRemoved;

    public bool AddEntity(SimulationEntity entity);
    public bool RemoveEntity(uint entityId);
    public void RemoveAllEntities();
    public bool EvaporateEntity(uint entityId);

    public Task RunAsync(CancellationToken ct);

    public IEnumerable<SimulationEntity> Observe();
}