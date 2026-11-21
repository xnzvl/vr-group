namespace Management;

public sealed class Application
    : IDisposable
{
    private readonly Displayer _displayer;
    private readonly Receiver _receiver;
    private readonly CancellationTokenSource _ctSource = new();

    public Application(Receiver receiver, Displayer displayer)
    {
        _receiver = receiver;
        _displayer = displayer;
    }

    public Task Start()
    {
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _ctSource.Dispose();
    }
}