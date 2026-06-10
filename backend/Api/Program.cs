using Api;
using Api.Middlewares;
using Infrastructure.Persistence;
using Infrastructure.Seeding;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;

/*
 * API entry point — wires middleware, health checks, Swagger, and database seeding.
 */
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBackendServices(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Allow Flutter mobile app and local dev tools to call the API
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

// Skip migrate/seed during integration tests (Testing environment uses InMemory DB)
if (!app.Environment.IsEnvironment("Testing"))
    await DatabaseSeeder.MigrateAndSeedAsync(app.Services);

app.MapControllers();

// Root URL opens Swagger UI for quick manual testing
app.MapGet("/", () => Results.Redirect("/swagger"));

// Liveness probe — process is up
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// Readiness probe — API can reach MySQL
app.MapGet("/health/ready", async (AppDbContext db, CancellationToken ct) =>
{
    var dbOk = await db.Database.CanConnectAsync(ct);
    if (!dbOk)
        return Results.Json(new { status = "unhealthy", database = "disconnected" }, statusCode: 503);

    return Results.Ok(new { status = "healthy", database = "connected" });
});

app.Lifetime.ApplicationStarted.Register(() =>
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var server = app.Services.GetRequiredService<IServer>();
    var addresses = server.Features.Get<IServerAddressesFeature>()?.Addresses ?? app.Urls;

    foreach (var address in addresses)
        logger.LogInformation("🚀 Dotnet host port is running now: {Address}", address);
});

app.Run();

// Exposed for WebApplicationFactory integration tests
public partial class Program;
