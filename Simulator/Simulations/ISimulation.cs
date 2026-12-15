using Simulator.Entities;

namespace Simulator.Simulations;

public interface ISimulation
{
    public event EventHandler<SimulationEntity>? EntityAdded;
    public event EventHandler<SimulationEntity>? EntityRemoved;

    public bool AddEntity(SimulationEntity entity);
    public bool RemoveEntity(uint entityId);
    public void RemoveAllEntities();
    public bool EvaporateEntity(uint entityId);

    public void Run(CancellationToken ct);

    public IEnumerable<SimulationEntity> Observe();
}