namespace Simulator;

/// <param name="UpdateFrequency">Simulation update frequency in Hz</param>
public record Settings(
    int UpdateFrequency,
    int MaxDegreeOfParallelism
);