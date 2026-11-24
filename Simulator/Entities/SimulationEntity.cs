using Model.Entities;

namespace Simulator.Entities;

public abstract class SimulationEntity
    : Entity
{
    public abstract void Update(double delta);

    protected void Move(double delta)
    {
        Position += Velocity * delta;
    }
}