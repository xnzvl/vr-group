using Microsoft.Extensions.Logging;
using Simulator.Entities.Impl;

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

        PopulateSimulation();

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

    private void PopulateSimulation()
    {
        _simulation.AddEntity(new BrownianParticle(0, "Brownian Particle"));
    }

    public void Dispose()
    {
        _ctSource.Dispose();
    }
}