using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model.Entities;
using Serializer;
using Simulator.Configurations;
using Simulator.Entities;

namespace Simulator.Transmitters.Impl;

public class UdpClientTransmitter
    : ITransmitter, IDisposable
{
    private readonly IPEndPoint _endpoint;
    private readonly UdpClient _udpClient;

    private readonly uint _simulationHostId;
    private readonly uint _exerciseId;

    public UdpClientTransmitter(
            ILogger<UdpClientTransmitter> logger,
            IOptions<TransmitterOptions> transmitterOptions,
            IOptions<SimulationHostOptions> simulationHostOptions,
            IOptions<ExerciseOptions> exerciseOptions
    ) {
        var configurationValue = transmitterOptions.Value;

        _endpoint = new IPEndPoint(IPAddress.Parse(configurationValue.Hostname), configurationValue.Port);
        _udpClient = new UdpClient();

        _simulationHostId = simulationHostOptions.Value.Id;
        _exerciseId = exerciseOptions.Value.Id;

        logger.LogInformation($"UDP client targets: {_endpoint.Address}:{_endpoint.Port}");
    }

    public async Task TransmitEntityStateUpdateAsync(SimulationEntity entity)
    {
        var entityData = new EntityWithMetaData
        {
            MetaData = new EntityMetaData
            {
                HostId = _simulationHostId,
                ExerciseId = _exerciseId
            },
            Entity = entity
        };

        var entityBytes = EntitySerializer.Serialize(entityData);

        await _udpClient.SendAsync(entityBytes, entityBytes.Length, _endpoint);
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