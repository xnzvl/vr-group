namespace Simulator.Observers;

public interface IObserver
{
    public Task RunAsync(CancellationToken ct);
}