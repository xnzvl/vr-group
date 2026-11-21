using Management.Configurations;
using Microsoft.Extensions.Options;

namespace Management;

public class Receiver
{
    public Receiver(IOptions<ReceiverConfiguration> configuration)
    {
        
    }

    public Task Start()
    {
        return Task.CompletedTask;
    }
}