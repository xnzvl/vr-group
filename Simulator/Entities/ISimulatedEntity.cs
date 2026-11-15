using Net.Protocols.SSP;

namespace Simulator.Entities;

public interface ISimulatedEntity
{
    public uint Id { get; }

    public EntityIsActive IsActive { get; }
    public EntityIsMoving IsMoving { get; }

    public VectorRecord Position { get; }
    public VectorRecord Velocity { get; }

    public string Marking { get; }

    public void Update(double delta);
}