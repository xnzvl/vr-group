using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Simulator.Configurations;
using Simulator.Entities;
using Activity = Model.Activity;

namespace Simulator.Simulations.Impl;

public class SimpleSimulation
    : ISimulation
{
    public event ISimulation.EventTaskHandler<SimulationEntity>? EntityAdded;
    public event ISimulation.EventTaskHandler<SimulationEntity>? EntityRemoved;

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

    public async Task RunAsync(CancellationToken ct)
    {
        _logger.LogInformation("Simulation started.");

        var sleepTime = TimeSpan.FromSeconds(1.0 / _updateOptions.Frequency);
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = _parallelismOptions.MaxDegree,
            CancellationToken = ct
        };

        await UpdateLoopAsync(sleepTime, parallelOptions, ct);

        _logger.LogInformation("Simulation stopped.");
    }

    private async Task UpdateLoopAsync(TimeSpan sleepTime, ParallelOptions parallelOptions, CancellationToken ct)
    {
        var stopwatch = new Stopwatch();

        try
        {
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
                await Task.Delay(sleepTime - elapsedTime, ct);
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