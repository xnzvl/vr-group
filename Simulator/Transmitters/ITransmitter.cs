using Simulator.Entities;

namespace Simulator.Transmitters;

public interface ITransmitter
{
    public void TransmitEntityStateUpdate(SimulationEntity entity);
}