namespace Management.Displays;

public interface IDisplay
{
    public void Run(CancellationToken ct);
}