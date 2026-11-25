using Model;
using Simulator.Simulations;

namespace Simulator.Entities.Impl;

public class DyingEntity
    : BrownianParticle
{
    private readonly Action _leave;
    private double _timeToLive;

    public DyingEntity(Random random, double timeToLive, ISimulation simulation)
        :  base(random)
    {
        _timeToLive = timeToLive;
        _leave = () => simulation.RemoveEntity(Id);
    }

    public override void Update(double delta)
    {
        if (_timeToLive <= 0)
        {
            return;
        }

        var movingDelta = Math.Min(delta, _timeToLive);
        base.Update(movingDelta);

        _timeToLive -= movingDelta;
        if (_timeToLive <= 0)
        {;
            _leave();
        }
    }
}