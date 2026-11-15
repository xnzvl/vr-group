namespace Simulator;

class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Starting...");

        var settings = new Settings(50, 4);  // TODO: should be created from appsettings or something

        var ctSource = new CancellationTokenSource();
        var ct = ctSource.Token;

        Console.CancelKeyPress += (sender, eventArgs) =>  // TODO: polish
        {
            ctSource.Cancel();  // TODO: polish (ideally avoid the warning)
            eventArgs.Cancel = true;
        };

        var simulation = new Simulation(settings);
        var simulationRun = new CancellableMethod(simulation.Run, ct);

        var simulationThread = new Thread(simulationRun.Invoke);

        try
        {
            simulationThread.Start();
            simulationThread.Join();
        }
        finally
        {
            ctSource.Dispose();
        }

        Console.WriteLine("Finished!");
    }
}
