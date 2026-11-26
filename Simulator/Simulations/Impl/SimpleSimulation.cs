using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model;
using Simulator.Configurations;
using Simulator.Entities;

namespace Simulator.Simulations.Impl;

public class SimpleSimulation
    : ISimulation
{
    public event ISimulation.EventTaskHandler<SimulationEntity>? EntityAdded;
    public event ISimulation.EventTaskHandler<SimulationEntity>? EntityRemoved;

    private readonly ILogger<SimpleSimulation> _logger;
    private readonly ParallelismConfiguration _parallelismConfiguration;
    private readonly UpdateConfiguration _updateConfiguration;
    private readonly ConcurrentDictionary<uint, SimulationEntity> _entities = new();

    public SimpleSimulation(
            ILogger<SimpleSimulation> logger,
            IOptions<ParallelismConfiguration> parallelismOptions,
            IOptions<UpdateConfiguration> updateOptions
    ) {
        _logger = logger;
        _parallelismConfiguration = parallelismOptions.Value;
        _updateConfiguration = updateOptions.Value;
    }

    protected virtual void OnEntityAdded(SimulationEntity entity)
    {
        EntityAdded?.Invoke(this, entity);
    }

    protected virtual void OnEntityRemoved(SimulationEntity entity)
    {
        entity.Activity = Activity.Deactivated;
        EntityRemoved?.Invoke(this, entity);
    }

    public bool AddEntity(SimulationEntity entity)
    {
        var result = _entities.TryAdd(entity.Id, entity);
        if (result)
        {
            _logger.LogInformation($"Entity {entity.Id}:{entity.Marking} added.");
            OnEntityAdded(entity);
        }

        return result;
    }

    public bool RemoveEntity(uint entityId)
    {
        var result = _entities.TryRemove(entityId, out var entity);
        if (result)
        {
            _logger.LogInformation($"Entity {entity!.Id}:{entity.Marking} removed.");
            OnEntityRemoved(entity!);
        }

        return result;
    }

    public void RemoveAllEntities()
    {
        foreach (var entity in _entities.Values)
        {
            OnEntityRemoved(entity);
        }
        _entities.Clear();
    }

    public bool EvaporateEntity(uint entityId)
    {
        var result = _entities.TryRemove(entityId, out var entity);
        if (result)
        {
            _logger.LogInformation($"Entity {entity!.Id}:{entity.Marking} evaporated.");
        }
        return result;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        _logger.LogInformation("Simulation started.");

        var sleepTime = TimeSpan.FromSeconds(1.0 / _updateConfiguration.Frequency);
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = _parallelismConfiguration.MaxDegree,
            CancellationToken = ct
        };

        await UpdateLoop(sleepTime, parallelOptions, ct);

        _logger.LogInformation("Simulation stopped.");
    }

    private async Task UpdateLoop(TimeSpan sleepTime, ParallelOptions parallelOptions, CancellationToken ct)
    {
        var last = DateTime.Now;
        try
        {
            while (!ct.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var delta = (now - last).TotalSeconds;

                Parallel.ForEach(
                    _entities.Values, parallelOptions,
                    entity => entity.Update(delta)
                );

                last = now;
                await Task.Delay(sleepTime, ct);
            }
        }
        catch (TaskCanceledException)      { /* Swallowing the exception on purpose. */ }
        catch (OperationCanceledException) { /* Swallowing the exception on purpose. */ }
        finally
        {
            RemoveAllEntities();
        }
    }

    public IEnumerable<SimulationEntity> Observe()
    {
        return _entities.Values;
    }
}