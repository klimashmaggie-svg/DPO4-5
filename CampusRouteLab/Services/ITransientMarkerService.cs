namespace CampusRouteLab.Services;

public interface ITransientMarkerService
{
    Guid MarkerId { get; }
}

public class TransientMarkerService : ITransientMarkerService
{
    public Guid MarkerId { get; } = Guid.NewGuid();
}