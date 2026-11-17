using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Simulator.Entities;
using Simulator.Options;

namespace Simulator;

public class Simulation
{
    public delegate Task EventTaskHandler<in TEventArgs>(object sender, TEventArgs e);

    public event EventTaskHandler<ISimulatedEntity>? EntityAdded;
    public event EventTaskHandler<ISimulatedEntity>? EntityRemoved;

    public uint ExerciseId { get; private set; }

    private readonly ILogger<Simulation> _logger;
    private readonly ParallelismOptions _parallelismOptions;
    private readonly UpdateOptions _updateOptions;
    private readonly ConcurrentDictionary<uint, ISimulatedEntity> _entities;

    public Simulation(
            ILogger<Simulation> logger,
            IOptions<ExerciseOptions> exerciseOptions,
            IOptions<ParallelismOptions> parallelismOptions,
            IOptions<UpdateOptions> updateOptions
    ) {
        ExerciseId = exerciseOptions.Value.Id;

        _logger = logger;
        _parallelismOptions = parallelismOptions.Value;
        _updateOptions = updateOptions.Value;
        _entities = new ConcurrentDictionary<uint, ISimulatedEntity>();
    }

    protected virtual void OnSimulatedEntityAdded(ISimulatedEntity e)
    {
        EntityAdded?.Invoke(this, e);
    }

    protected virtual void OnSimulatedEntityRemoved(ISimulatedEntity e)
    {
        EntityRemoved?.Invoke(this, e);
    }

    public bool AddSubject(ISimulatedEntity entity)
    {
        var result = _entities.TryAdd(entity.Id, entity);
        if (result)
        {
            OnSimulatedEntityAdded(entity);
        }

        return result;
    }

    public bool RemoveSubject(uint entityId)
    {
        var result = _entities.TryRemove(entityId, out var entity);
        if (result)
        {
            OnSimulatedEntityRemoved(entity!);
        }

        return result;
    }

    public async Task Run(CancellationToken ct)
    {
        _logger.LogInformation("Simulation started.");

        var sleepTime = TimeSpan.FromMilliseconds(1 / _updateOptions.Frequency);
        var previous = DateTime.Now;
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = _parallelismOptions.MaxDegree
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

    public IEnumerable<ISimulatedEntity> Observe()
    {
        return _entities.Values;
    }
}