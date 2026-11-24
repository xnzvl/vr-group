using Model;

namespace Simulator.Entities.Impl;

public class BrownianParticle
    : SimulationEntity
{
    private const double VelocityChangeInterval = 0.5;

    private double _deltaAccumulator = 0;

    public BrownianParticle()
    {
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
                    X = Random.Shared.NextDouble() * 2 - 1,
                    Y = Random.Shared.NextDouble() * 2 - 1,
                    Z = Random.Shared.NextDouble() * 2 - 1
                };
                _deltaAccumulator = 0;
            }
        }
    }
}