using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;
using ProtoBuf;
using Simulator.Configurations;
using Simulator.Entities;

namespace Simulator.Network.Impl;

public sealed class UdpClientNetwork
    : INetwork, IDisposable
{
    private static ProtocolUnit CraftEntityStateUpdateProtocolUnit(uint exerciseId, ISimulatedEntity entity)
    {
        return new ProtocolUnit
        {
            Header = new PUHeader
            {
                ProtocolVersion = ProtocolVersion.ProtocolVersionSsp10,
                PuType = PUType.PuTypeEntityStateUpdate,
                Exercise = exerciseId
            },
            EntityStateUpdate = new EntityStateUpdate
            {
                EntityId = new SimulationAddressRecord
                {
                    EntityNumber = entity.Id,
                    SimhostNumber = 0  // TODO: make it dependent on the machine
                },
                IsActive = entity.IsActive,
                IsMoving = entity.IsMoving,
                EntityPosition = entity.Position,
                EntityVelocity = entity.Velocity,
                Marking = entity.Marking
            }
        };
    }

    private readonly ILogger<UdpClientNetwork> _logger;  // TODO: use it or remove it
    private readonly IPEndPoint _endpoint;
    private readonly UdpClient _udpClient;

    public UdpClientNetwork(ILogger<UdpClientNetwork> logger, IOptions<NetworkConfiguration> networkConfiguration)
    {
        var configurationValue = networkConfiguration.Value;

        _logger = logger;
        _endpoint = new IPEndPoint(IPAddress.Parse(configurationValue.Hostname), configurationValue.Port);
        _udpClient = new UdpClient();

        _logger.LogInformation($"UDP client targets: {_endpoint.Address}:{_endpoint.Port}");
    }

    public async Task IssueEntityStateUpdateAsync(uint exerciseId, ISimulatedEntity entity)
    {
        using var memoryStream = new MemoryStream();
        Serializer.Serialize(memoryStream, CraftEntityStateUpdateProtocolUnit(exerciseId, entity));

        var serializedBytes = memoryStream.ToArray();
        await _udpClient.SendAsync(serializedBytes, serializedBytes.Length, _endpoint);
    }

    public void Dispose()
    {
        _udpClient.Dispose();
    }
}