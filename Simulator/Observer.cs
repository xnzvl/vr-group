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
    private readonly ParallelismOptions _parallelismOptions;
    private readonly Simulation _simulation;
    private readonly INetwork _network;

    private readonly Dictionary<uint, DateTime> _lastEsuIssued;

    public Observer(
            ILogger<Observer> logger,
            IOptions<EntityStateUpdateOptions> esuOptions,
            IOptions<ParallelismOptions> parallelismOptions,
            Simulation simulation,
            INetwork network
    ) {
        _logger = logger;
        _esuOptions = esuOptions.Value;
        _parallelismOptions = parallelismOptions.Value;
        _simulation = simulation;
        _network = network;

        _lastEsuIssued = new Dictionary<uint, DateTime>();

        _simulation.EntityAdded += EntityAddedHandler;
        _simulation.EntityRemoved += EntityRemovedHandler;
    }

    private async Task EntityAddedHandler(object? sender, ISimulatedEntity entity)
    {
        await _network.IssueEntityStateUpdateAsync(_simulation.ExerciseId, entity);
        _lastEsuIssued[entity.Id] = DateTime.Now;
        _logger.LogInformation($"Entity {entity.Id}:{entity.Marking} was added.");  // TODO: note logging
    }

    private async Task EntityRemovedHandler(object? sender, ISimulatedEntity entity)
    {
        await _network.IssueEntityStateUpdateAsync(_simulation.ExerciseId, entity);
        _lastEsuIssued.Remove(entity.Id);
        _logger.LogInformation($"Entity {entity.Id}:{entity.Marking} was removed.");  // TODO: note logging
    }

    public async Task Run(CancellationToken ct)
    {
        _logger.LogInformation("Starting observation...");

        var parallelOptions = new ParallelOptions
        {
            CancellationToken = ct,
            MaxDegreeOfParallelism = _parallelismOptions.MaxDegree
        };

        try
        {
            while (!ct.IsCancellationRequested)
            {
                await Parallel.ForEachAsync(
                    _simulation.Observe(), parallelOptions,
                    async (entity, _) => await ManageEntityStateUpdate(entity)
                );

                await Task.Delay(_esuOptions.MinimumInterval, ct);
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
            await _network.IssueEntityStateUpdateAsync(_simulation.ExerciseId, entity);
            _lastEsuIssued[entity.Id] = DateTime.Now;
        }
    }
}