using Microsoft.Extensions.Logging;

namespace Simulator;

public sealed class Application
    : IDisposable
{
    private readonly ILogger<Application> _logger;
    private readonly Simulation _simulation;
    private readonly Observer _observer;
    private readonly CancellationTokenSource _ctSource;

    public Application(ILogger<Application> logger, Simulation simulation, Observer observer)
    {
        _logger = logger;
        _simulation = simulation;
        _observer = observer;
        _ctSource = new CancellationTokenSource();
    }

    public async Task Start()
    {
        _logger.LogInformation("Starting application...");

        Console.CancelKeyPress += HandleCancelKeyPress;

        var ct = _ctSource.Token;

        var observerTask = Task.Run(() => _observer.Run(ct), ct);
        var simulationTask = Task.Run(() => _simulation.Run(ct), ct);

        await observerTask;
        await simulationTask;

        _logger.LogInformation("Application terminated.");
    }

    private void HandleCancelKeyPress(object? _, ConsoleCancelEventArgs eventArgs)
    {
        _logger.LogInformation("Terminating application...");
        _ctSource.Cancel();
        eventArgs.Cancel = true;
    }

    public void Dispose()
    {
        _ctSource.Dispose();
    }
}