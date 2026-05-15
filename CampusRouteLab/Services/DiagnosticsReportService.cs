namespace CampusRouteLab.Services;

// Композитный сервис, собирающий зависимости через конструктор
public class DiagnosticsReportService
{
    public IAppInfoService AppInfo { get; }
    public IRequestContextService RequestContext { get; }
    public ITransientMarkerService Transient { get; }

    public DiagnosticsReportService(IAppInfoService appInfo, IRequestContextService requestContext, ITransientMarkerService transient)
    {
        AppInfo = appInfo;
        RequestContext = requestContext;
        Transient = transient;
    }
}