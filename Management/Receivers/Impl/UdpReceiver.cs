using System.Net;
using System.Net.Sockets;
using Management.EntityUpdates;
using Management.Options;
using Microsoft.Extensions.Options;
using Serializer;

namespace Management.Receivers.Impl;

public class UdpReceiver
    : IReceiver, IDisposable
{
    private readonly IEntityUpdates _entityUpdates;
    private readonly UdpClient _udpClient;
    private readonly uint _exerciseId;

    private IPEndPoint _endpoint;

    public UdpReceiver(IOptions<ReceiverOptions> configuration, IEntityUpdates entityUpdates)
    {
        var configurationValue = configuration.Value;

        _endpoint = new IPEndPoint(IPAddress.Parse(configurationValue.Host), configurationValue.Port);

        _entityUpdates = entityUpdates;
        _udpClient = new UdpClient(_endpoint);
        _exerciseId = configurationValue.ExerciseId;
    }

    public void Run(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            if (_udpClient.Available > 0)
            {
                var udpResult = _udpClient.Receive(ref _endpoint);
                var entityData = EntitySerializer.Deserialize(udpResult);

                if (entityData.MetaData.ExerciseId == _exerciseId)
                {
                    _entityUpdates.IssueEntityUpdate(entityData);
                }
            }
            else
            {
                Thread.Sleep(100);
            }
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _udpClient.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}