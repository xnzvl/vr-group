using Microsoft.Extensions.Logging;
using Simulator.Utilities;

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

    private void HandleCancelKeyPress(object? _, ConsoleCancelEventArgs eventArgs)
    {
        _logger.LogInformation("Terminating application...");
        _ctSource.Cancel();
        eventArgs.Cancel = true;
    }

    public void Start()
    {
        _logger.LogInformation("Starting application...");

        Console.CancelKeyPress += HandleCancelKeyPress;

        var ct = _ctSource.Token;

        var simulationRunMethod = new CancellableMethod(_simulation.Run, ct);
        var simulationThread = new Thread(simulationRunMethod.Invoke);

        var observerRunMethod = new CancellableMethod(_observer.Run, ct);
        var observerThread = new Thread(observerRunMethod.Invoke);

        simulationThread.Start();
        observerThread.Start();

        simulationThread.Join();
        observerThread.Join();

        _logger.LogInformation("Application terminated.");
    }

    public void Dispose()
    {
        _ctSource.Dispose();
    }
}