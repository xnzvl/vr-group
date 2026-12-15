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

    public void Start()
    {
        _logger.LogInformation("Starting application...");

        Console.CancelKeyPress += HandleCancelKeyPress;

        var simulationCt = _simulationCancellationSource.Token;
        var observerCt = _observerCancellationSource.Token;

        PopulateSimulation();
        var controlledEntity = new ControllableEntity{ Id = 7, Marking = "User" };
        _simulation.AddEntity(controlledEntity);

        var observerThread = new Thread(() => _observer.Run(observerCt));
        observerThread.Start();

        var simulationThread = new Thread(() => _simulation.Run(simulationCt));
        var controllerThread = new Thread(() => ControlEntityAsync(controlledEntity, simulationCt));
        simulationThread.Start();
        controllerThread.Start();

        simulationThread.Join();
        controllerThread.Join();

        _observerCancellationSource.Cancel();
        observerThread.Join();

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
        _simulation.AddEntity(
            new AssignmentEntity(random)
            {
                Id = 3,
                Marking = "Assignment Entity"
            }
        );
    }

    private static void ControlEntityAsync(ControllableEntity entity, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            if (Console.KeyAvailable)
            {
                var consoleKeyInfo = Console.ReadKey(true);
                ProcessInput(consoleKeyInfo, entity);
            }

            Thread.Sleep(25);
        }
    }

    private static void ProcessInput(ConsoleKeyInfo consoleKeyInfo, ControllableEntity entity)
    {
        if (consoleKeyInfo.Modifiers != ConsoleModifiers.None)
        {
            return;
        }

        switch (consoleKeyInfo.Key)
        {
            case ConsoleKey.UpArrow:
                entity.Forward();
                break;
            case ConsoleKey.DownArrow:
                entity.Backward();
                break;
            case ConsoleKey.RightArrow:
                entity.Right();
                break;
            case ConsoleKey.LeftArrow:
                entity.Left();
                break;
            case ConsoleKey.Spacebar:
                entity.Up();
                break;
            case ConsoleKey.C:
                entity.Down();
                break;
        }
    }

    public void Dispose()
    {
        _observerCancellationSource.Dispose();
        _simulationCancellationSource.Dispose();
    }
}