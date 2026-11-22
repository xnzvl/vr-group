using System.Net;
using System.Net.Sockets;
using Management.Configurations;
using Management.Displays;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;
using ProtoBuf;

namespace Management.Receivers.Impl;

public class UdpReceiver
    : IReceiver, IDisposable
{
    private int _isDisposed;

    private readonly IDisplay _display;
    private readonly UdpClient _udpClient;
    private readonly uint _exerciseId;

    public UdpReceiver(IOptions<ReceiverConfiguration> configuration, IDisplay display)
    {
        var configurationValue = configuration.Value;
        var endpoint = new IPEndPoint(IPAddress.Parse(configurationValue.Host), configurationValue.Port);

        _display = display;
        _udpClient = new UdpClient(endpoint);
        _exerciseId = configurationValue.ExerciseId;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var udpResult = await _udpClient.ReceiveAsync(ct);
            var esuPu = Serializer.Deserialize<ProtocolUnit>(udpResult.Buffer);

            _display.UpdateEntity(esuPu.EntityStateUpdate);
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