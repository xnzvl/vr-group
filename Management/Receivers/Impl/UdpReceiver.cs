using Management.Configurations;
using Microsoft.Extensions.Options;

namespace Management.Receivers.Impl;

public class UdpReceiver
    : IReceiver
{
    public UdpReceiver(IOptions<ReceiverConfiguration> configuration)
    {
        
    }

    public Task StartAsync(CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}