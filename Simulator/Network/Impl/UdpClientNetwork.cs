using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProtoBuf;
using Simulator.Entities;
using Simulator.Options;

namespace Simulator.Network.Impl;

public sealed class UdpClientNetwork
    : INetwork, IDisposable
{
    private readonly ILogger<UdpClientNetwork> _logger;
    private readonly UdpClient _udpClient;

    public UdpClientNetwork(ILogger<UdpClientNetwork> logger, IOptions<NetworkOptions> networkOptions)
    {
        _logger = logger;

        var options = networkOptions.Value;
        _udpClient = new UdpClient(options.Hostname, options.Port);
    }

    public void IssueEntityStateUpdate(uint simulationId, ISimulatedEntity entity)  // TODO: async would be better
    {
        using var memoryStream = new MemoryStream();
        Serializer.Serialize(memoryStream, entity);

        var serializedBytes = memoryStream.ToArray();
        _udpClient.Send(serializedBytes, serializedBytes.Length);
    }

    public void Dispose()
    {
        _udpClient.Dispose();
    }
}