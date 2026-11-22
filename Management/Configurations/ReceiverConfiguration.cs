namespace Management.Configurations;

public record ReceiverConfiguration
{
    public required string Host { get; init; }
    public int Port { get; init; }
    public uint ExerciseId { get; init; }
}