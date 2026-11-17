using Net.Protocols.SSP;
using Simulator.Utilities;

namespace Simulator.Entities.Impl;

public class AssignmentEntity  // TODO: come up with a proper self-explanatory name
    : ISimulatedEntity
{
    private const int MovingPeriod = 10;
    private const int StationaryPeriod = 5;
    private const int VelocityChangeInterval = 2;

    public uint Id { get; }

    public EntityIsActive IsActive => EntityIsActive.EntityIsActiveActive;
    public EntityIsMoving IsMoving { get; private set; } = EntityIsMoving.EntityIsMovingMoving;

    public VectorRecord Position { get; private set; } = new() { X = 0, Y = 0, Z = 0 };
    public VectorRecord Velocity { get; private set; }

    public string Marking { get; }

    private readonly Random _random = new();

    private double _deltaAccumulator = 0;
    private double _velocityDeltaAccumulator = 0;
 
    public AssignmentEntity(uint id, string marking)
    {
        Id = id;
        Marking = marking;

        Velocity = GenerateRandomVelocity();
    }

    public void Update(double delta)
    {
        while (delta > 0)
        {
            switch (IsMoving)
            {
                case EntityIsMoving.EntityIsMovingStationary:
                    delta = ConsumeStationaryDelta(delta);
                    break;
                case EntityIsMoving.EntityIsMovingMoving:
                    delta = ConsumeMovingDelta(delta);
                    break;
                case EntityIsMoving.EntityIsMovingUnspecified:
                default:
                    return;
            }
        }
    }

    private VectorRecord GenerateRandomVelocity()
    {
        return new VectorRecord
        {
            X = _random.NextDouble() * 2 - 1,
            Y = _random.NextDouble() * 2 - 1,
            Z = 0
        };
    }

    private VectorRecord GenerateRandomlyAdjustedVelocity()
    {
        return _random.Next(0, 2) == 0
            ? new VectorRecord
            {
                X = _random.NextDouble() * 2 - 1,
                Y = Velocity.Y,
                Z = 0
            }
            : new VectorRecord
            {
                X = Velocity.X,
                Y = _random.NextDouble() * 2 - 1,
                Z = 0
            };
    }

    private void Move(double delta)
    {
        Position = Position.Add(Velocity.Scale(delta));
    }

    private double ConsumeStationaryDelta(double delta)
    {
        var maxStationaryDelta = StationaryPeriod - _deltaAccumulator;
        var stationaryDelta = Math.Min(maxStationaryDelta, delta);

        _deltaAccumulator += stationaryDelta;

        if (_deltaAccumulator >= StationaryPeriod)
        {
            IsMoving = EntityIsMoving.EntityIsMovingMoving;
            Velocity = GenerateRandomVelocity();
            _deltaAccumulator = 0;
            _velocityDeltaAccumulator = 0;
        }

        return delta - stationaryDelta;
    }

    private double ConsumeMovingDelta(double delta)
    {
        var maxMovingDelta = MovingPeriod - _deltaAccumulator;
        var maxSameVelocityDelta = VelocityChangeInterval - _velocityDeltaAccumulator;
        var movingDelta = Math.Min(Math.Min(maxMovingDelta, maxSameVelocityDelta), delta);

        Position = Position.Add(Velocity.Scale(movingDelta));
        _deltaAccumulator += movingDelta;
        _velocityDeltaAccumulator += movingDelta;

        if (_velocityDeltaAccumulator >= VelocityChangeInterval)
        {
            Velocity = GenerateRandomlyAdjustedVelocity();
        }

        if (_deltaAccumulator >= MovingPeriod)
        {
            IsMoving = EntityIsMoving.EntityIsMovingStationary;
            Velocity = new VectorRecord { X = 0, Y = 0, Z = 0 };
            _deltaAccumulator = 0;
        }

        return delta - movingDelta;
    }
}