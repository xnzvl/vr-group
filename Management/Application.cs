using Management.Displays;
using Management.Receivers;

namespace Management;

public sealed class Application
    : IDisposable
{
    private readonly IDisplay _display;
    private readonly IReceiver _receiver;
    private readonly CancellationTokenSource _ctSource = new();

    public Application(IReceiver receiver, IDisplay display)
    {
        _receiver = receiver;
        _display = display;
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