using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Simulator.Entities;
using Simulator.Options;

namespace Simulator;

public class Simulation
{
    public event EventHandler<ISimulatedEntity>? SimulatedEntityAdded;
    public event EventHandler<ISimulatedEntity>? SimulatedEntityRemoved;

    public uint ExerciseId { get; private set; }

    private readonly ILogger<Simulation> _logger;
    private readonly UpdateOptions _updateOptions;
    private readonly ConcurrentDictionary<uint, ISimulatedEntity> _entities;

    public Simulation(ILogger<Simulation> logger, IOptions<UpdateOptions> updateOptions)
    {
        var randomBytes = new byte[sizeof(uint)];
        Random.Shared.NextBytes(randomBytes);
        ExerciseId = BitConverter.ToUInt32(randomBytes);  // TODO: convert to Options

        _logger = logger;
        _updateOptions = updateOptions.Value;
        _entities = new ConcurrentDictionary<uint, ISimulatedEntity>();
    }

    protected virtual void OnSimulatedEntityAdded(ISimulatedEntity e)
    {
        SimulatedEntityAdded?.Invoke(this, e);
    }

    protected virtual void OnSimulatedEntityRemoved(ISimulatedEntity e)
    {
        SimulatedEntityRemoved?.Invoke(this, e);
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

    public void Run(CancellationToken ct)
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
                _entities, options,
                entityKeyValue => entityKeyValue.Value.Update(delta)  // TODO: try-catch
            );

            previous = current;

            Thread.Sleep(sleepTime);
        }

        _logger.LogInformation("Simulation stopped.");
    }

    public IEnumerable<ISimulatedEntity> Observe()
    {
        return _entities.Values;
    }
}