using CampusRouteLab.Models;
using CampusRouteLab.Services;
using CampusRouteLab.Middleware;
using CampusRouteLab.Extensions;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// === КОНФИГУРАЦИЯ ===
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// === РЕГИСТРАЦИЯ СЕРВИСОВ ===
builder.Services.AddCampusServices();
builder.Services.AddHealthChecks();

// === CORS ===
builder.Services.AddCors(options =>
{
    options.AddPolicy("CampusPolicy", policy =>
        policy.WithOrigins("https://campus.local")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// === SWAGGER (только Development) ===
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo 
        { 
            Title = "CampusRouteLab API", 
            Version = "v1" 
        });
    });
}

var app = builder.Build();

// === MIDDLEWARE PIPELINE ===
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CampusRouteLab v1"));
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("CampusPolicy");
app.UseRequestAudit();

// === HEALTH CHECKS ===
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new HealthCheckOptions 
{ 
    Predicate = check => check.Tags.Contains("ready") 
});

// === ОСНОВНЫЕ МАРШРУТЫ ===
app.MapGet("/", () => Results.Json(new 
{ 
    Service = "CampusRouteLab", 
    Purpose = "Routing & DI Diagnostic Service",
    Environment = app.Environment.EnvironmentName,
    Sections = new[] { "/students", "/reports", "/portal", "/files", "/routes", "/diag" } 
}))
.WithName("GetRoot");

// === СТУДЕНТЫ ===
app.MapGet("/students", GetStudentsList)
    .WithName("GetAllStudentGroups");

app.MapGet("/students/{group}", (string group, IStudentCatalogService catalog) =>
{
    var data = catalog.GetGroup(group);
    return data is not null 
        ? Results.Ok(data) 
        : Results.NotFound(new { error = $"Group '{group}' not found" });
})
.WithName("GetStudentsByGroup");

app.MapGet("/students/{group}/{id:guid}", (string group, Guid id, IStudentCatalogService catalog) =>
{
    var student = catalog.GetStudent(group, id);
    return student is not null 
        ? Results.Ok(student) 
        : Results.NotFound(new { error = "Student not found" });
})
.WithName("GetStudentById");

// === ОТЧЁТЫ ===
app.MapGet("/reports/{section?}", (string? section) =>
{
    section ??= "overview";
    return Results.Ok(new { section, message = $"Report generated for: {section}", timestamp = DateTime.UtcNow });
})
.WithName("GetReport");

// === ПОРТАЛ ===
app.MapGet("/portal/{module=home}/{page=index}/{id?}", 
    (string module, string page, string? id) => 
        Results.Text($"Module: {module} | Page: {page} | ID: {id ?? "None"}"))
    .WithName("GetPortalPage");

// === ФАЙЛЫ ===
app.MapGet("/files/{**path}", (string path) => 
    Results.Text($"Catch-all path captured: {path}"));

// === ДИАГНОСТИКА ===
app.MapGet("/routes", (EndpointDataSource endpointDataSource) =>
{
    var endpoints = endpointDataSource.Endpoints
        .Where(e => e.DisplayName != null)
        .Select(e => e.DisplayName);
        
    return Results.Text(string.Join("\n", endpoints));
})
.WithName("ListRegisteredRoutes");

app.MapGet("/diag/lifetimes", 
    (IAppInfoService singleton, IRequestContextService scoped, ITransientMarkerService transient, DiagnosticsReportService report) =>
    Results.Ok(new
    {
        DirectResolution = new 
        { 
            Singleton = singleton.AppInstanceId, 
            Scoped = scoped.RequestId, 
            Transient = transient.MarkerId 
        },
        ViaCompositeService = new 
        { 
            Singleton = report.AppInfo.AppInstanceId, 
            Scoped = report.RequestContext.RequestId, 
            Transient = report.Transient.MarkerId 
        },
        Note = "Singleton и Scoped идентичны в рамках запроса. Transient создаётся заново при каждом разрешении."
    }))
.WithName("CheckLifetimes");

app.MapGet("/diag/lifetimes/check", (IServiceProvider sp) =>
{
    var t1 = sp.GetRequiredService<ITransientMarkerService>().MarkerId;
    var t2 = sp.GetRequiredService<ITransientMarkerService>().MarkerId;
    return Results.Ok(new { Transient1 = t1, Transient2 = t2, AreDifferent = t1 != t2 });
})
.WithName("CheckTransientLifetimes");

app.MapGet("/diag/request-services", (HttpContext context) =>
{
    var scoped = context.RequestServices.GetRequiredService<IRequestContextService>();
    return Results.Ok(new { Source = "HttpContext.RequestServices", RequestId = scoped.RequestId });
})
.WithName("GetRequestServices");

app.MapGet("/diag/app-services", () =>
{
    var singleton = app.Services.GetRequiredService<IAppInfoService>();
    return Results.Ok(new 
    { 
        Source = "app.Services (Root Container)", 
        AppInstanceId = singleton.AppInstanceId, 
        StartedAt = singleton.StartedAt 
    });
})
.WithName("GetAppServices");

// === FALLBACK ===
app.MapFallback(() => Results.NotFound(new { error = "Resource not found" }));

app.Run();

// === ВЫНЕСЕННЫЕ ОБРАБОТЧИКИ ===
static IResult GetStudentsList(IStudentCatalogService catalog)
{
    try
    {
        var groups = catalog.GetAllGroups()
            .Select(g => new { g.GroupName, StudentCount = g.Students.Count })
            .OrderBy(g => g.GroupName);
            
        return Results.Ok(new { count = groups.Count(), data = groups });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
    }
}