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
    private readonly EntityStateUpdateOptions _esuOptions;
    private readonly ParallelismOptions _parallelismOptions;
    private readonly ISimulation _simulation;
    private readonly ITransmitter _transmitter;

    private readonly Dictionary<uint, DateTime> _lastEsuIssued = new();

    public SimpleObserver(
            ILogger<SimpleObserver> logger,
            IOptions<EntityStateUpdateOptions> esuOptions,
            IOptions<ParallelismOptions> parallelismOptions,
            ISimulation simulation,
            ITransmitter transmitter
    ) {
        _logger = logger;
        _esuOptions = esuOptions.Value;
        _parallelismOptions = parallelismOptions.Value;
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
        catch (TaskCanceledException) { /* Swallowing the exception on purpose. */ }

        _logger.LogInformation("Observation stopped.");
    }

    private async Task ManageEntityStateUpdate(SimulationEntity entity)
    {
        int esuInterval;
        switch (entity.StateOfMotion)
        {
            case StateOfMotion.Moving:
                esuInterval = _esuOptions.MinimumInterval;
                break;
            case StateOfMotion.Stationary:
                esuInterval = _esuOptions.HeartbeatInterval;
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