using Net.Protocols.SSP;
using Simulator.Utilities;

namespace Simulator.Entities.Impl;

public class BrownianParticle
    : ISimulatedEntity
{
    public uint Id { get; }

    public EntityIsActive IsActive => EntityIsActive.EntityIsActiveActive;
    public EntityIsMoving IsMoving => EntityIsMoving.EntityIsMovingMoving;

    public VectorRecord Position { get; private set; } = new VectorRecord{ X = 0, Y = 0, Z = 0 };
    public VectorRecord Velocity { get; private set;  } = new VectorRecord{ X = 0, Y = 0, Z = 0 };

    public string Marking { get; }

    private DateTime _lastVelocityUpdate = DateTime.Now;

    public BrownianParticle(uint id, string marking)
    {
        Id = id;
        Marking = marking;
    }

    public void Update(double delta)
    {
        Position = Position.Add(Velocity.Scale(delta));

        var now = DateTime.Now;
        if (_lastVelocityUpdate.AddSeconds(0.5) < now)
        {
            Velocity = new VectorRecord
            {
                X = Random.Shared.NextDouble() * 2 - 1,
                Y = Random.Shared.NextDouble() * 2 - 1,
                Z = Random.Shared.NextDouble() * 2 - 1
            };

            _lastVelocityUpdate = now;
        }
    }
}