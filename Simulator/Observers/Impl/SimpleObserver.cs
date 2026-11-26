using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model;
using Simulator.Configurations;
using Simulator.Entities;
using Simulator.Simulations;
using Simulator.Transmitters;

namespace Simulator.Observers.Impl;

public class SimpleObserver
    : IObserver
{
    private readonly ILogger<SimpleObserver> _logger;
    private readonly EntityStateUpdateConfiguration _esuConfiguration;
    private readonly ParallelismConfiguration _parallelismConfiguration;
    private readonly ISimulation _simulation;
    private readonly ITransmitter _transmitter;

    private readonly Dictionary<uint, DateTime> _lastEsuIssued = new();

    public SimpleObserver(
            ILogger<SimpleObserver> logger,
            IOptions<EntityStateUpdateConfiguration> esuOptions,
            IOptions<ParallelismConfiguration> parallelismOptions,
            ISimulation simulation,
            ITransmitter transmitter
    ) {
        _logger = logger;
        _esuConfiguration = esuOptions.Value;
        _parallelismConfiguration = parallelismOptions.Value;
        _simulation = simulation;
        _transmitter = transmitter;

        _simulation.EntityAdded += EntityAddedHandler;
        _simulation.EntityRemoved += EntityRemovedHandler;
    }

    private async Task EntityAddedHandler(object? sender, SimulationEntity entity)
    {
        _lastEsuIssued[entity.Id] = DateTime.Now;
        _logger.LogInformation($"Entity {entity.Id}:{entity.Marking} was added.");  // TODO: note logging

        await _transmitter.TransmitEntityStateUpdateAsync(entity);
        _lastEsuIssued[entity.Id] = DateTime.Now;
    }

    private async Task EntityRemovedHandler(object? sender, SimulationEntity entity)
    {
        _lastEsuIssued.Remove(entity.Id);
        _logger.LogInformation($"Entity {entity.Id}:{entity.Marking} was removed.");  // TODO: note logging

        await _transmitter.TransmitEntityStateUpdateAsync(entity);
        _lastEsuIssued[entity.Id] = DateTime.Now;
    }

    public async Task RunAsync(CancellationToken ct)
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
            /* Swallowing the exception on purpose. */
        }

        _logger.LogInformation("Observation stopped.");
    }

    private async Task ManageEntityStateUpdate(SimulationEntity entity)
    {
        int esuInterval;
        switch (entity.StateOfMotion)
        {
            case StateOfMotion.Moving:
                esuInterval = _esuConfiguration.MinimumInterval;
                break;
            case StateOfMotion.Stationary:
                esuInterval = _esuConfiguration.HeartbeatInterval;
                break;
            case StateOfMotion.Unspecified:
                return;
            default:
                throw new InvalidEnumArgumentException();
        }

        var lastEsuIssued = _lastEsuIssued[entity.Id];
        var elapsed = (DateTime.Now - lastEsuIssued).TotalMilliseconds;

        if (elapsed > esuInterval)
        {
            await _transmitter.TransmitEntityStateUpdateAsync(entity);
            _lastEsuIssued[entity.Id] = DateTime.Now;
        }
    }
}