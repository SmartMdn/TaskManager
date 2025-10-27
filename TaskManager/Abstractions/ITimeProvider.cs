namespace TaskManager.Abstractions;

public interface ITimeProvider
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}
