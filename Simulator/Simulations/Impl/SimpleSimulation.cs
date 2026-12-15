using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Simulator.Entities;
using Simulator.Options;
using Activity = Model.Activity;

namespace Simulator.Simulations.Impl;

public class SimpleSimulation
    : ISimulation
{
    public event EventHandler<SimulationEntity>? EntityAdded;
    public event EventHandler<SimulationEntity>? EntityRemoved;

    private readonly ILogger<SimpleSimulation> _logger;
    private readonly ParallelismOptions _parallelismOptions;
    private readonly UpdateOptions _updateOptions;
    private readonly ConcurrentDictionary<uint, SimulationEntity> _entities = new();

    public SimpleSimulation(
            ILogger<SimpleSimulation> logger,
            IOptions<ParallelismOptions> parallelismOptions,
            IOptions<UpdateOptions> updateOptions
    ) {
        _logger = logger;
        _parallelismOptions = parallelismOptions.Value;
        _updateOptions = updateOptions.Value;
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
        else
        {
            _logger.LogWarning($"Entity {entity.Id}:{entity.Marking} can't be added. ID {entity.Id} is already present.");
        }

        return result;
    }

    public bool RemoveEntity(uint entityId)
    {
        var result = _entities.TryRemove(entityId, out var entity);
        if (result)
        {
            _logger.LogInformation($"Entity {entity!.Id}:{entity.Marking} removed.");
            OnEntityRemoved(entity);
        }
        else
        {
            _logger.LogWarning($"ID {entityId} is not present.");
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
        else
        {
            _logger.LogWarning($"ID {entityId} is not present.");
        }
        return result;
    }

    public void Run(CancellationToken ct)
    {
        _logger.LogInformation("Simulation started.");

        var sleepTime = TimeSpan.FromSeconds(1.0 / _updateOptions.Frequency);
        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = _parallelismOptions.MaxDegree };
        var stopwatch = new Stopwatch();

        while (!ct.IsCancellationRequested)
        {
            stopwatch.Stop();
            var delta = stopwatch.Elapsed.TotalSeconds;                

            stopwatch.Restart();
            Parallel.ForEach(
                _entities.Values, parallelOptions,
                entity => entity.Update(delta)
            );
            stopwatch.Stop();
            var elapsedTime = stopwatch.Elapsed;

            stopwatch.Start();
            Thread.Sleep(sleepTime - elapsedTime);
        }

        RemoveAllEntities();

        _logger.LogInformation("Simulation stopped.");
    }

    public IEnumerable<SimulationEntity> Observe()
    {
        return _entities.Values;
    }
}