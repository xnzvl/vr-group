using System.CommandLine;

namespace Management;

internal static class Program
{
    private static int Main(string[] args)
    {
        var rootCommand = new RootCommand(
            "Management application that listens for UDP SSP Protocol Units messages over UDP\n" +
            "on specified network interface/address and port, writing to console\n" +
            "currently simulated entities on the network and on the specified exercise."
        ) {
            TreatUnmatchedTokensAsErrors = true
        };

        var hostArgument = new Argument<string>("hostname")
        {
            Arity = ArgumentArity.ExactlyOne,
            Description = "Hostname (interface/address)"
        };
        rootCommand.Add(hostArgument);

        var portArgument = new Argument<int>("port")
        {
            Arity = ArgumentArity.ExactlyOne,
            Description = "Port number"
        };
        rootCommand.Add(portArgument);

        var exerciseArgument = new Option<uint>("--exercise")
        {
            Arity = ArgumentArity.ExactlyOne,
            DefaultValueFactory = _ => 0,
            Description = "Exercise ID"
        };
        rootCommand.Add(exerciseArgument);

        rootCommand.SetAction(
            parseResult =>
            {
                Console.WriteLine(
                    $"HOST: {parseResult.GetValue(hostArgument)}, " +
                    $"PORT: {parseResult.GetValue(portArgument)}, " +
                    $"EXERCISE: {parseResult.GetValue(exerciseArgument)}"
                );
            }
        );

        var parseResult = rootCommand.Parse(args);
        return parseResult.Invoke();
    }
}
