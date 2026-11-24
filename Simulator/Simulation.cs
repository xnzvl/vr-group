using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Simulator.Configurations;
using Simulator.Entities;

namespace Simulator;

public class Simulation
{
    public delegate Task EventTaskHandler<in TEventArgs>(object sender, TEventArgs e);

    public event EventTaskHandler<SimulationEntity>? EntityAdded;
    public event EventTaskHandler<SimulationEntity>? EntityRemoved;

    public uint ExerciseId { get; private set; }

    private readonly ILogger<Simulation> _logger;
    private readonly ParallelismConfiguration _parallelismConfiguration;
    private readonly UpdateConfiguration _updateConfiguration;
    private readonly ConcurrentDictionary<uint, SimulationEntity> _entities = new();

    public Simulation(
            ILogger<Simulation> logger,
            IOptions<ExerciseConfiguration> exerciseOptions,
            IOptions<ParallelismConfiguration> parallelismOptions,
            IOptions<UpdateConfiguration> updateOptions
    ) {
        ExerciseId = exerciseOptions.Value.Id;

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
        EntityRemoved?.Invoke(this, entity);
    }

    public bool AddEntity(SimulationEntity entity)
    {
        var result = _entities.TryAdd(entity.Id, entity);
        if (result)
        {
            OnEntityAdded(entity);
        }

        return result;
    }

    public bool RemoveEntity(uint entityId)
    {
        var result = _entities.TryRemove(entityId, out var entity);
        if (result)
        {
            OnEntityRemoved(entity!);
        }

        return result;
    }

    public async Task Run(CancellationToken ct)
    {
        _logger.LogInformation("Simulation started.");

        var sleepTime = TimeSpan.FromMilliseconds(1 / _updateConfiguration.Frequency);
        var previous = DateTime.Now;
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = _parallelismConfiguration.MaxDegree
        };

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var current = DateTime.Now;
                var delta = (current - previous).TotalSeconds;

                Parallel.ForEach(
                    _entities.Values, parallelOptions,
                    entity => entity.Update(delta)  // TODO: try-catch
                );

                previous = current;

                await Task.Delay(sleepTime, ct);
            }
        }
        catch (TaskCanceledException)
        {
            // Swallowing the exception on purpose.
        }

        _logger.LogInformation("Simulation stopped.");
    }

    public IEnumerable<SimulationEntity> Observe()
    {
        return _entities.Values;
    }
}