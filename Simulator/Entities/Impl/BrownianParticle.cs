using Net.Protocols.SSP;
using Simulator.Utilities;

namespace Simulator.Entities.Impl;

public class BrownianParticle
    : ISimulatedEntity
{
    private const double VelocityChangeInterval = 0.5;

    public uint Id { get; }

    public EntityIsActive IsActive => EntityIsActive.EntityIsActiveActive;
    public EntityIsMoving IsMoving => EntityIsMoving.EntityIsMovingMoving;

    public VectorRecord Position { get; private set; } = new() { X = 0, Y = 0, Z = 0 };
    public VectorRecord Velocity { get; private set;  } = new() { X = 0, Y = 0, Z = 0 };

    public string Marking { get; }

    private double _deltaAccumulator = 0;

    public BrownianParticle(uint id, string marking)
    {
        Id = id;
        Marking = marking;
    }

    public void Update(double delta)
    {
        while (delta > 0)
        {
            var movingDelta = Math.Min(VelocityChangeInterval - _deltaAccumulator, delta);
            
            Position = Position.Add(Velocity.Scale(delta));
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