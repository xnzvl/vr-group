using System.Net;
using System.Net.Sockets;
using Management.Configurations;
using Management.EntityUpdates;
using Microsoft.Extensions.Options;
using Serializer;

namespace Management.Receivers.Impl;

public class UdpReceiver
    : IReceiver, IDisposable
{
    private int _isDisposed;

    private readonly IEntityUpdates _entityUpdates;
    private readonly UdpClient _udpClient;
    private readonly uint _exerciseId;

    public UdpReceiver(IOptions<ReceiverConfiguration> configuration, IEntityUpdates entityUpdates)
    {
        var configurationValue = configuration.Value;
        var endpoint = new IPEndPoint(IPAddress.Parse(configurationValue.Host), configurationValue.Port);

        _entityUpdates = entityUpdates;
        _udpClient = new UdpClient(endpoint);
        _exerciseId = configurationValue.ExerciseId;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var udpResult = await _udpClient.ReceiveAsync(ct);
            var entityData = EntitySerializer.Deserialize(udpResult.Buffer);

            if (entityData.MetaData.ExerciseId == _exerciseId)
            {
                _entityUpdates.IssueEntityUpdate(entityData);
            }
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && Interlocked.Exchange(ref _isDisposed, 1) == 0)
        {
            _udpClient.Dispose();
        }
    }
}