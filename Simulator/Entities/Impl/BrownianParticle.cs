using Net.Protocols.SSP;

namespace Simulator.Entities.Impl;

public class BrownianParticle
    : MovingEntity
{
    private const double VelocityChangeInterval = 0.5;

    private double _deltaAccumulator = 0;

    public BrownianParticle(uint id, string marking)
        : base(id, marking)
    {
        IsActive = EntityIsActive.EntityIsActiveActive;
        IsMoving = EntityIsMoving.EntityIsMovingMoving;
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
                Velocity = new VectorRecord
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