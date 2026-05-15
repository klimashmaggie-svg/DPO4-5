using Microsoft.AspNetCore.Builder;

namespace CampusRouteLab.Middleware;

public static class RequestAuditExtensions
{
    public static IApplicationBuilder UseRequestAudit(this IApplicationBuilder app)
        => app.UseMiddleware<RequestAuditMiddleware>();
}