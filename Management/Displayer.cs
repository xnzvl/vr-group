using Management.Configurations;
using Microsoft.Extensions.Options;

namespace Management;

public class Displayer
{
    public Displayer(IOptions<DisplayConfiguration> configuration)
    {
        
    }

    public Task Start()
    {
        return Task.CompletedTask;
    }
}