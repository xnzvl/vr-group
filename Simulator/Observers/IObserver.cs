namespace Simulator.Observers;

public interface IObserver
{
    public void Run(CancellationToken ct);
}