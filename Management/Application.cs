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

    public async Task Start()
    {
        Console.CancelKeyPress += HandleCancelKeyPress;

        var ct = _ctSource.Token;

        var displayTask = Task.Run(() => _display.StartAsync(ct), ct);
        var receiverTask = Task.Run(() => _receiver.StartAsync(ct), ct);

        await receiverTask;
        await displayTask;
    }

    private void HandleCancelKeyPress(object? _, ConsoleCancelEventArgs eventArgs)
    {
        _ctSource.Cancel();
        eventArgs.Cancel = true;
    }

    public void Dispose()
    {
        _ctSource.Dispose();
    }
}