namespace Management.Options;

public record ReceiverOptions
{
    public required string Host { get; init; }
    public int Port { get; init; }
    public uint ExerciseId { get; init; }
}