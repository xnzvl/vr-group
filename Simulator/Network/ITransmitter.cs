using Simulator.Entities;

namespace Simulator.Network;

public interface ITransmitter
{
    public Task TransmitEntityStateUpdateAsync(SimulationEntity entity);
}