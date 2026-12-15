namespace Management.Receivers;

public interface IReceiver
{
    public void Run(CancellationToken ct);
}