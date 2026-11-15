using System.Collections.Concurrent;

namespace Simulator;

public class Simulation
{
    public event EventHandler<ISimulatedEntity>? SimulatedEntityAdded;
    public event EventHandler<ISimulatedEntity>? SimulatedEntityRemoved;

    public uint Id { get; private set; }

    private readonly Settings _settings;
    private readonly ConcurrentDictionary<uint, ISimulatedEntity> _entities;

    public Simulation(Settings settings)
    {
        var randomBytes = new byte[sizeof(uint)];
        Random.Shared.NextBytes(randomBytes);
        Id = BitConverter.ToUInt32(randomBytes);

        _settings = settings;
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
        var previous = DateTime.Now;
        var options = new ParallelOptions { MaxDegreeOfParallelism = _settings.MaxDegreeOfParallelism };
        var sleepTime = TimeSpan.FromMilliseconds(1 / _settings.UpdateFrequency);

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
    }

    public IEnumerable<ISimulatedEntity> Observe()
    {
        return _entities.Values;
    }
}