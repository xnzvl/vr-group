namespace Simulator.Entities.Impl;

public abstract class TimeToActionEntity
    : BrownianParticle
{
    private double _timeToAction;

    protected Action? Action;

    protected TimeToActionEntity(Random random, double timeToAction)
        : base(random)
    {
        _timeToAction = timeToAction;
    }

    public override void Update(double delta)
    {
        if (_timeToAction <= 0)
        {
            return;
        }

        var movingDelta = Math.Min(delta, _timeToAction);
        base.Update(movingDelta);

        _timeToAction -= movingDelta;
        if (_timeToAction <= 0)
        {
            Action?.Invoke();
        }
    }
}