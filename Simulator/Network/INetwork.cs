using Simulator.Entities;

namespace Simulator.Network;

public interface INetwork
{
    public void IssueEntityStateUpdate(uint simulationId, ISimulatedEntity entity);
}