using TaskManager.Abstractions;

namespace TaskManager.Infrastructure;

public class SystemTimeProvider : ITimeProvider
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
}
