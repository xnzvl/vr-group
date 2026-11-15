namespace Simulator.Utilities;

// TODO: doc type-safe approach (https://learn.microsoft.com/en-us/dotnet/standard/threading/creating-threads-and-passing-data-at-start-time)
public class CancellableMethod
{
    private readonly Action<CancellationToken> _cancellableAction;
    private readonly CancellationToken _ct;

    public CancellableMethod(Action<CancellationToken> cancellableAction, CancellationToken ct)
    {
        _cancellableAction = cancellableAction;
        _ct = ct;
    }

    public void Invoke()
    {
        _cancellableAction.Invoke(_ct);
    }
}