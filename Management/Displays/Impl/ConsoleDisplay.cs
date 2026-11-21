using Management.Configurations;
using Microsoft.Extensions.Options;

namespace Management.Displays.Impl;

public class ConsoleDisplay
    : IDisplay
{
    public ConsoleDisplay(IOptions<DisplayConfiguration> configuration)
    {
        
    }

    public Task StartAsync(CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}