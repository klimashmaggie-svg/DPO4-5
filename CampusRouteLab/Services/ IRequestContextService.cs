namespace CampusRouteLab.Services;

public interface IRequestContextService
{
    Guid RequestId { get; }
    DateTime CreatedAt { get; }
}

public class RequestContextService : IRequestContextService
{
    public Guid RequestId { get; } = Guid.NewGuid();
    public DateTime CreatedAt { get; } = DateTime.UtcNow;
}