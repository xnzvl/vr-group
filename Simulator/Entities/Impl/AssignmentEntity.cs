using Net.Protocols.SSP;

namespace Simulator.Entities.Impl;

public class AssignmentEntity  // TODO: come up with a proper self-explanatory name
    : MovingEntity
{
    private const int MovingPeriod = 10;
    private const int StationaryPeriod = 5;
    private const int VelocityChangeInterval = 2;

    private readonly Random _random;

    private double _deltaAccumulator = 0;
    private double _velocityDeltaAccumulator = 0;
 
    public AssignmentEntity(uint id, string marking, Random random)
        : base(id, marking)
    {
        IsActive = EntityIsActive.EntityIsActiveActive;
        IsMoving = EntityIsMoving.EntityIsMovingMoving;
        Velocity = GenerateRandomVelocity();

        _random = random;
    }

    public override void Update(double delta)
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

        Move(movingDelta);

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