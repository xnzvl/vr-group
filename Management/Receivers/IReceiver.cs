namespace Management.Receivers;

public interface IReceiver
{
    public Task StartAsync(CancellationToken ct);
}