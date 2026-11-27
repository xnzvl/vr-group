using Model;

namespace Simulator.Entities.Impl;

public class AssignmentEntity  // TODO: come up with a proper self-explanatory name
    : SimulationEntity
{
    private const int MovingPeriod = 10;
    private const int StationaryPeriod = 5;
    private const int VelocityChangeInterval = 2;

    private readonly Random _random;

    private double _deltaAccumulator = 0;
    private double _velocityDeltaAccumulator = 0;
 
    public AssignmentEntity(Random random)
    {
        _random = random;

        Activity = Activity.Active;
        StateOfMotion = StateOfMotion.Moving;
        Velocity = GenerateRandomVelocity();
    }

    public override void Update(double delta)
    {
        while (delta > 0)
        {
            switch (StateOfMotion)
            {
                case StateOfMotion.Stationary:
                    delta = ConsumeStationaryDelta(delta);
                    break;
                case StateOfMotion.Moving:
                    delta = ConsumeMovingDelta(delta);
                    break;
                case StateOfMotion.Unspecified:
                default:
                    return;
            }
        }
    }

    private Vector3D GenerateRandomVelocity()
    {
        return new Vector3D
        {
            X = _random.NextDouble() * 2 - 1,
            Y = _random.NextDouble() * 2 - 1,
            Z = 0
        };
    }

    private Vector3D GenerateRandomlyAdjustedVelocity()
    {
        return _random.Next(0, 2) == 0
            ? new Vector3D
            {
                X = _random.NextDouble() * 2 - 1,
                Y = Velocity.Y,
                Z = 0
            }
            : new Vector3D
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
            StateOfMotion = StateOfMotion.Moving;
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

        if (_deltaAccumulator >= MovingPeriod)
        {
            StateOfMotion = StateOfMotion.Stationary;
            _deltaAccumulator = 0;

            Velocity = new Vector3D(0, 0, 0);
            _velocityDeltaAccumulator = 0;
        }
        else if (_velocityDeltaAccumulator >= VelocityChangeInterval)
        {
            Velocity = GenerateRandomlyAdjustedVelocity();
            _velocityDeltaAccumulator = 0;
        }

        return delta - movingDelta;
    }
}