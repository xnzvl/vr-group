using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Simulator.Entities;
using Simulator.Options;

namespace Simulator;

public class Simulation
{
    public delegate Task EventTaskHandler<in TEventArgs>(object sender, TEventArgs e)
        where TEventArgs : allows ref struct;

    public event EventTaskHandler<ISimulatedEntity>? EntityAdded;
    public event EventTaskHandler<ISimulatedEntity>? EntityRemoved;

    public uint ExerciseId { get; private set; }

    private readonly ILogger<Simulation> _logger;
    private readonly UpdateOptions _updateOptions;
    private readonly ConcurrentDictionary<uint, ISimulatedEntity> _entities;

    public Simulation(
            ILogger<Simulation> logger,
            IOptions<UpdateOptions> updateOptions,
            IOptions<ExerciseOptions> exerciseOptions
    ) {
        ExerciseId = exerciseOptions.Value.Id;

        _logger = logger;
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

    public Task Run(CancellationToken ct)
    {
        _logger.LogInformation("Simulation started.");

        var options = new ParallelOptions();
        if (_updateOptions.MaxDegreeOfParallelism != null)
        {
            options.MaxDegreeOfParallelism = _updateOptions.MaxDegreeOfParallelism.Value;
        }

        var sleepTime = TimeSpan.FromMilliseconds(1 / _updateOptions.Frequency);
        var previous = DateTime.Now;

        while (!ct.IsCancellationRequested)
        {
            var current = DateTime.Now;
            var delta = (current - previous).TotalMilliseconds;

            Parallel.ForEach(
                _entities.Values, options,
                entity => entity.Update(delta)  // TODO: try-catch
            );

            previous = current;

            Thread.Sleep(sleepTime);
        }

        _logger.LogInformation("Simulation stopped.");
        return Task.CompletedTask;
    }

    public IEnumerable<ISimulatedEntity> Observe()
    {
        return _entities.Values;
    }
}