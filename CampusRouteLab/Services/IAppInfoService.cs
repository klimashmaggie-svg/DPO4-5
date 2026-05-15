namespace CampusRouteLab.Services;

public interface IAppInfoService
{
    Guid AppInstanceId { get; }
    DateTime StartedAt { get; }
}

public class AppInfoService : IAppInfoService
{
    public Guid AppInstanceId { get; } = Guid.NewGuid();
    public DateTime StartedAt { get; } = DateTime.UtcNow;
}