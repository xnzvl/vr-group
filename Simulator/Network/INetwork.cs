using Simulator.Entities;

namespace Simulator.Network;

public interface INetwork  // TODO: rename to Transmitter/Sender
{
    public Task IssueEntityStateUpdateAsync(SimulationEntity entity);
}