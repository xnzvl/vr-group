using System.Net;
using System.Net.Sockets;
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

    public void Start()
    {
        Console.CancelKeyPress += HandleCancelKeyPress;

        var ct = _ctSource.Token;

        var receiverThread = new Thread(() => _receiver.Run(ct));
        var displayThread = new Thread(() => _display.Run(ct));
        receiverThread.Start();
        displayThread.Start();

        receiverThread.Join();
        displayThread.Join();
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