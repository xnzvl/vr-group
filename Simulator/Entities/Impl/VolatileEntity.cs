using Model;
using Simulator.Simulations;

namespace Simulator.Entities.Impl;

public class VolatileEntity
    : TimeToActionEntity
{
    public VolatileEntity(Random random, double timeToLive, ISimulation simulation)
        : base(random, timeToLive)
    {
        Action = () => simulation.EvaporateEntity(Id);
    }
}