using Simulator.Entities;

namespace Simulator.Transmitters;

public interface ITransmitter
{
    public Task TransmitEntityStateUpdateAsync(SimulationEntity entity);
}