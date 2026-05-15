using CampusRouteLab.Services;
using Microsoft.AspNetCore.Http;

namespace CampusRouteLab.Middleware;

public class RequestAuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAppInfoService _appInfo; // Singleton внедряется в конструктор

    // ВАЖНО: Scoped/Transient НЕ внедряются в конструктор middleware!
    public RequestAuditMiddleware(RequestDelegate next, IAppInfoService appInfo)
    {
        _next = next;
        _appInfo = appInfo;
    }

    // Scoped и Transient получаются как параметры InvokeAsync (на каждый запрос свои экземпляры)
    public async Task InvokeAsync(HttpContext context, IRequestContextService requestContext, ITransientMarkerService transientMarker)
    {
        // Логирование до обработки
        context.Items["RequestStart"] = DateTime.UtcNow;

        await _next(context); // Передаём управление следующему middleware

        // Добавляем диагностические заголовки после ответа
        context.Response.Headers.Append("X-App-Instance", _appInfo.AppInstanceId.ToString());
        context.Response.Headers.Append("X-Request-Id", requestContext.RequestId.ToString());
        context.Response.Headers.Append("X-Transient-Id", transientMarker.MarkerId.ToString());

        // Диагностика для /diag путей
        if (context.Request.Path.StartsWithSegments("/diag"))
        {
            Console.WriteLine($"[RequestAudit] /diag accessed. RequestId: {requestContext.RequestId}");
        }
    }
}