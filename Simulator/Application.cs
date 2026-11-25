using Microsoft.Extensions.Logging;
using Simulator.Entities.Impl;
using Simulator.Observers;
using Simulator.Simulations;

namespace Simulator;

public sealed class Application
    : IDisposable
{
    private readonly ILogger<Application> _logger;
    private readonly ISimulation _simulation;
    private readonly IObserver _observer;
    private readonly CancellationTokenSource _observerCancellationSource = new();
    private readonly CancellationTokenSource _simulationCancellationSource = new();

    public Application(ILogger<Application> logger, ISimulation simulation, IObserver observer)
    {
        _logger = logger;
        _simulation = simulation;
        _observer = observer;
    }

    public async Task Start()
    {
        _logger.LogInformation("Starting application...");

        Console.CancelKeyPress += HandleCancelKeyPress;

        var simulationCt = _simulationCancellationSource.Token;
        var observerCt = _observerCancellationSource.Token;

        PopulateSimulation();

        var observerTask = Task.Run(() => _observer.RunAsync(observerCt), observerCt);
        var simulationTask = Task.Run(() => _simulation.RunAsync(simulationCt), simulationCt);

        await simulationTask;

        await _observerCancellationSource.CancelAsync();
        await observerTask;

        _logger.LogInformation("Application terminated.");
    }

    private void HandleCancelKeyPress(object? _, ConsoleCancelEventArgs eventArgs)
    {
        _logger.LogInformation("Terminating application...");
        _simulationCancellationSource.Cancel();
        eventArgs.Cancel = true;
    }

    private void PopulateSimulation()
    {
        var random = new Random();

        _simulation.AddEntity(
            new BrownianParticle(random)
            {
                Id = 0,
                Marking = "Brownian Particle"
            }
        );

        _simulation.AddEntity(
            new DyingEntity(random, 5, _simulation)
            {
                Id = 1,
                Marking = "Dying Entity"
            }
        );

        _simulation.AddEntity(
            new VolatileEntity(random, 6, _simulation)
            {
                Id = 2,
                Marking = "Volatile Entity"
            }
        );
    }

    public void Dispose()
    {
        _observerCancellationSource.Dispose();
        _simulationCancellationSource.Dispose();
    }
}