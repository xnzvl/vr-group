using Net.Protocols.SSP;
using Simulator.Utilities;

namespace Simulator.Entities.Impl;

public abstract class MovingEntity
    : ISimulatedEntity
{
    public uint Id { get; }

    public EntityIsActive IsActive { get; protected set; }
    public EntityIsMoving IsMoving { get; protected set; }

    public VectorRecord Position { get; private set; } = new() { X = 0, Y = 0, Z = 0 };
    public VectorRecord Velocity { get; protected set; } = new() { X = 0, Y = 0, Z = 0 };

    public string Marking { get; }

    protected MovingEntity(uint id, string marking)
    {
        Id = id;
        Marking = marking;
    }

    public abstract void Update(double delta);

    protected void Move(double delta)
    {
        Position = Position.Add(Velocity.Scale(delta));
    }
}