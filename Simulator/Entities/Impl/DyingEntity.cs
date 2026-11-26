using Model;
using Simulator.Simulations;

namespace Simulator.Entities.Impl;

public class DyingEntity
    : TimeToActionEntity
{
    public DyingEntity(Random random, double timeToLive, ISimulation simulation)
        : base(random, timeToLive)
    {
        Action = () =>
        {
            StateOfMotion = StateOfMotion.Unspecified;
            simulation.RemoveEntity(Id);
        };
    }
}