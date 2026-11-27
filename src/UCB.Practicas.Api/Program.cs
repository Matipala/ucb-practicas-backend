using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi;
using UCB.Practicas.Analytics;
using UCB.Practicas.CareerConfig;
using UCB.Practicas.Careers;
using UCB.Practicas.Companies;
using UCB.Practicas.Documents;
using UCB.Practicas.Evaluation;
using UCB.Practicas.Identity;
using UCB.Practicas.Infrastructure;
using UCB.Practicas.Internships;
using UCB.Practicas.Monitoring;
using UCB.Practicas.Users;

const string DevCorsPolicy = "DevFrontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Plataforma de Prácticas Preprofesionales - UCB Santa Cruz",
        Version = "v1",
        Description = "API REST del sistema multicarrera de gestión de prácticas preprofesionales."
    });
});

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddPolicy(DevCorsPolicy, policy =>
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Límite por IP para el inicio de sesión: mitiga fuerza bruta.
    options.AddPolicy("auth", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            }));
});

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "No se configuró la cadena de conexión 'Default'. " +
        "Defínala en appsettings.Development.json o en la variable ConnectionStrings__Default.");

builder.Services
    .AddHealthChecks()
    .AddNpgSql(connectionString, name: "postgresql", tags: ["db"]);

builder.Services.AddInfrastructure(connectionString);

// Punto de composición del monolito modular: cada módulo registra sus propios servicios.
builder.Services.AddIdentityModule(builder.Configuration);

builder.Services
    .AddUsersModule()
    .AddCareersModule()
    .AddCareerConfigModule()
    .AddCompaniesModule()
    .AddInternshipsModule()
    .AddDocumentsModule()
    .AddMonitoringModule()
    .AddEvaluationModule()
    .AddAnalyticsModule();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Aplica migraciones y datos iniciales solo en desarrollo.
    await app.Services.InitializeDatabaseAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "UCB Prácticas API v1");
        options.DocumentTitle = "UCB Prácticas - API";
    });
}

app.UseCors(DevCorsPolicy);
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = WriteHealthResponse
}).AllowAnonymous();

app.Run();

static Task WriteHealthResponse(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";

    return context.Response.WriteAsJsonAsync(new
    {
        status = report.Status.ToString(),
        totalDurationMs = Math.Round(report.TotalDuration.TotalMilliseconds, 2),
        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description,
            durationMs = Math.Round(entry.Value.Duration.TotalMilliseconds, 2)
        })
    });
}
