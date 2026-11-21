namespace Management.Displays;

public interface IDisplay
{
    public Task StartAsync(CancellationToken ct);
}