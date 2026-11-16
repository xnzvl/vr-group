using Simulator.Entities;

namespace Simulator.Network;

public interface INetwork
{
    public Task IssueEntityStateUpdateAsync(uint exerciseId, ISimulatedEntity entity);
}