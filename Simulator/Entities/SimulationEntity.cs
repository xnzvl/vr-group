using Model.Entities;

namespace Simulator.Entities;

public abstract class SimulationEntity
    : Entity
{
    public virtual void Update(double delta)
    {
        Move(delta);
    }

    protected void Move(double delta)
    {
        Position += Velocity * delta;
    }
}