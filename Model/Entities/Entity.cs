namespace Model.Entities;

public class Entity
{
    public required uint Id { get; init; }

    public Activity Activity { get; set; } = Activity.Unspecified;
    public StateOfMotion StateOfMotion { get; set; } = StateOfMotion.Unspecified;

    public Vector3D Position { get; set; } = new(0, 0, 0);
    public Vector3D Velocity { get; set; } = new(0, 0, 0);

    public required string Marking { get; init; }
}