using Model;

namespace Simulator.Entities.Impl;

public class ControllableEntity
    : SimulationEntity
{
    public ControllableEntity()
    {
        Activity = Activity.Active;
        StateOfMotion = StateOfMotion.Stationary;
    }

    private void AdjustStateOfMotion()
    {
        StateOfMotion = Velocity is { X: 0, Y: 0, Z: 0 } ? StateOfMotion.Stationary : StateOfMotion.Moving;
    }

    public void Up()
    {
        Velocity = new Vector3D
        {
            X = Velocity.X,
            Y = Velocity.Y,
            Z = Math.Min(Velocity.Z + 1, 1)
        };
        AdjustStateOfMotion();
    }

    public void Down()
    {
        Velocity = new Vector3D
        {
            X = Velocity.X,
            Y = Velocity.Y,
            Z = Math.Max(Velocity.Z - 1, -1)
        };
        AdjustStateOfMotion();
    }

    public void Right()
    {
        Velocity = new Vector3D
        {
            X = Velocity.X,
            Y = Math.Min(Velocity.Y + 1, 1),
            Z = Velocity.Z
        };
        AdjustStateOfMotion();
    }

    public void Left()
    {
        Velocity = new Vector3D
        {
            X = Velocity.X,
            Y = Math.Max(Velocity.Y - 1, -1),
            Z = Velocity.Z
        };
        AdjustStateOfMotion();
    }

    public void Forward()
    {
        Velocity = new Vector3D
        {
            X = Math.Min(Velocity.X + 1, 1),
            Y = Velocity.Y,
            Z = Velocity.Z
        };
        AdjustStateOfMotion();
    }

    public void Backward()
    {
        Velocity = new Vector3D
        {
            X = Math.Max(Velocity.X - 1, -1),
            Y = Velocity.Y,
            Z = Velocity.Z
        };
        AdjustStateOfMotion();
    }
}