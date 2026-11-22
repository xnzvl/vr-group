using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;
using Simulator.Configurations;
using Simulator.Entities;
using Simulator.Network;

namespace Simulator;

public class Observer
{
    private readonly ILogger<Observer> _logger;
    private readonly EntityStateUpdateConfiguration _esuConfiguration;
    private readonly ParallelismConfiguration _parallelismConfiguration;
    private readonly Simulation _simulation;
    private readonly INetwork _network;

    private readonly Dictionary<uint, DateTime> _lastEsuIssued = new();

    public Observer(
            ILogger<Observer> logger,
            IOptions<EntityStateUpdateConfiguration> esuOptions,
            IOptions<ParallelismConfiguration> parallelismOptions,
            Simulation simulation,
            INetwork network
    ) {
        _logger = logger;
        _esuConfiguration = esuOptions.Value;
        _parallelismConfiguration = parallelismOptions.Value;
        _simulation = simulation;
        _network = network;

        _simulation.EntityAdded += EntityAddedHandler;
        _simulation.EntityRemoved += EntityRemovedHandler;
    }

    private async Task EntityAddedHandler(object? sender, ISimulatedEntity entity)
    {
        _lastEsuIssued[entity.Id] = DateTime.Now;
        _logger.LogInformation($"Entity {entity.Id}:{entity.Marking} was added.");  // TODO: note logging
        await _network.IssueEntityStateUpdateAsync(_simulation.ExerciseId, entity);
    }

    private async Task EntityRemovedHandler(object? sender, ISimulatedEntity entity)
    {
        _lastEsuIssued.Remove(entity.Id);
        _logger.LogInformation($"Entity {entity.Id}:{entity.Marking} was removed.");  // TODO: note logging
        await _network.IssueEntityStateUpdateAsync(_simulation.ExerciseId, entity);
    }

    public async Task Run(CancellationToken ct)
    {
        _logger.LogInformation("Starting observation...");

        var parallelOptions = new ParallelOptions
        {
            CancellationToken = ct,
            MaxDegreeOfParallelism = _parallelismConfiguration.MaxDegree
        };

        try
        {
            while (!ct.IsCancellationRequested)
            {
                await Parallel.ForEachAsync(
                    _simulation.Observe(), parallelOptions,
                    async (entity, _) => await ManageEntityStateUpdate(entity)
                );

                await Task.Delay(_esuConfiguration.MinimumInterval, ct);
            }
        }
        catch (TaskCanceledException)
        {
            // Swallowing the exception on purpose.
        }

        _logger.LogInformation("Observation stopped.");
    }

    private async Task ManageEntityStateUpdate(ISimulatedEntity entity)
    {
        int esuInterval;
        switch (entity.IsMoving)
        {
            case EntityIsMoving.EntityIsMovingMoving:
                esuInterval = _esuConfiguration.MinimumInterval;
                break;
            case EntityIsMoving.EntityIsMovingStationary:
                esuInterval = _esuConfiguration.HeartbeatInterval;
                break;
            case EntityIsMoving.EntityIsMovingUnspecified:
                return;
            default:
                throw new InvalidEnumArgumentException();
        }

        var lastEsuIssued = _lastEsuIssued[entity.Id];
        var elapsed = (DateTime.Now - lastEsuIssued).TotalMilliseconds;

        if (elapsed > esuInterval)
        {
            await _network.IssueEntityStateUpdateAsync(_simulation.ExerciseId, entity);
            _lastEsuIssued[entity.Id] = DateTime.Now;
        }
    }
}