using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;
using Simulator.Entities;
using Simulator.Network;
using Simulator.Options;

namespace Simulator;

public class Observer
{
    private readonly ILogger<Observer> _logger;
    private readonly EntityStateUpdateOptions _esuOptions;
    private readonly Simulation _simulation;
    private readonly INetwork _network;

    private readonly Dictionary<uint, DateTime> _lastEsuIssued;

    public Observer(
            ILogger<Observer> logger,
            IOptions<EntityStateUpdateOptions> esuOptions,
            Simulation simulation,
            INetwork network
    ) {
        _logger = logger;
        _esuOptions = esuOptions.Value;
        _simulation = simulation;
        _network = network;

        _lastEsuIssued = new Dictionary<uint, DateTime>();
    }

    private void SimulatedEntityChangeHandler(object? sender, ISimulatedEntity entity)
    {
        _network.IssueEntityStateUpdate(_simulation.ExerciseId, entity);
    }

    public void Run(CancellationToken ct)
    {
        _logger.LogInformation("Observation started.");

        _simulation.SimulatedEntityAdded += SimulatedEntityChangeHandler;
        _simulation.SimulatedEntityRemoved += SimulatedEntityChangeHandler;

        while (!ct.IsCancellationRequested)
        {
            foreach (var entity in _simulation.Observe())
            {
                ManageEntityStateUpdate(entity);
            }

            Thread.Sleep(_esuOptions.MinimumInterval);
        }

        _simulation.SimulatedEntityAdded -= SimulatedEntityChangeHandler;
        _simulation.SimulatedEntityRemoved -= SimulatedEntityChangeHandler;

        _logger.LogInformation("Observation stopped.");
    }

    private void ManageEntityStateUpdate(ISimulatedEntity entity)
    {
        int esuInterval;
        switch (entity.IsMoving)
        {
            case EntityIsMoving.EntityIsMovingMoving:
                esuInterval = _esuOptions.MinimumInterval;
                break;
            case EntityIsMoving.EntityIsMovingStationary:
                esuInterval = _esuOptions.HeartbeatInterval;
                break;
            case EntityIsMoving.EntityIsMovingUnspecified:
                return;
            default:
                throw new InvalidEnumArgumentException();
        }

        var lastEsuIssued = _lastEsuIssued[entity.Id];
        var elapsed = (lastEsuIssued - DateTime.Now).TotalMilliseconds;

        if (elapsed > esuInterval)
        {
            _network.IssueEntityStateUpdate(_simulation.ExerciseId, entity);
            _lastEsuIssued[entity.Id] = DateTime.Now;
        }
    }
}