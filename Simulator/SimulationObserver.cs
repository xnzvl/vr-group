using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;
using Simulator.Options;

namespace Simulator;

public class SimulationObserver
{
    private readonly ILogger<SimulationObserver> _logger;
    private readonly EntityStateUpdateOptions _esuOptions;
    private readonly Simulation _simulation;

    private readonly Dictionary<uint, DateTime> _lastEsuIssued;

    public SimulationObserver(ILogger<SimulationObserver> logger, IOptions<EntityStateUpdateOptions> esuOptions, Simulation simulation)
    {
        _logger = logger;
        _esuOptions = esuOptions.Value;
        _simulation = simulation;

        _lastEsuIssued = new Dictionary<uint, DateTime>();
    }

    private void SimulatedEntityAddedHandler(object? sender, ISimulatedEntity entity)
    {
        throw new NotImplementedException();
    }

    private void SimulatedEntityRemovedHandler(object? sender, ISimulatedEntity entity)
    {
        throw new NotImplementedException();
    }

    public void Run(CancellationToken ct)
    {
        _logger.LogInformation("Observation started.");

        _simulation.SimulatedEntityAdded += SimulatedEntityAddedHandler;
        _simulation.SimulatedEntityRemoved += SimulatedEntityRemovedHandler;

        while (!ct.IsCancellationRequested)
        {
            foreach (var entity in _simulation.Observe())
            {
                ManageEntityStateUpdate(entity);
            }

            Thread.Sleep(_esuOptions.MinimumInterval);
        }

        _simulation.SimulatedEntityAdded -= SimulatedEntityAddedHandler;
        _simulation.SimulatedEntityRemoved -= SimulatedEntityRemovedHandler;

        _logger.LogInformation("Observation stopped.");
    }

    public void ManageEntityStateUpdate(ISimulatedEntity entity)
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
            throw new NotImplementedException();
            _lastEsuIssued[entity.Id] = DateTime.Now;
        }
    }
}