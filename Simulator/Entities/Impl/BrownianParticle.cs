using Model;

namespace Simulator.Entities.Impl;

public class BrownianParticle
    : SimulationEntity
{
    protected const double VelocityChangeInterval = 0.5;

    private readonly Random _random;

    private double _deltaAccumulator = 0;

    public BrownianParticle(Random random)
    {
        _random = random;

        Activity = Activity.Active;
        StateOfMotion = StateOfMotion.Moving;
    }

    public override void Update(double delta)
    {
        while (delta > 0)
        {
            var movingDelta = Math.Min(VelocityChangeInterval - _deltaAccumulator, delta);

            Move(movingDelta);

            _deltaAccumulator += movingDelta;
            delta -= movingDelta;

            if (_deltaAccumulator >= VelocityChangeInterval)
            {
                Velocity = new Vector3D
                {
                    X = _random.NextDouble() * 2 - 1,
                    Y = _random.NextDouble() * 2 - 1,
                    Z = _random.NextDouble() * 2 - 1
                };
                _deltaAccumulator = 0;
            }
        }
    }
}