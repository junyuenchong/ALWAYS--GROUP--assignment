using Api.Common;
using Application.Auth.CQRS.Commands.Login;
using Application.Behaviors;
using Application.Interfaces;
using Infrastructure.Identity;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api;

/*
 * Registers Application + Infrastructure services for the API host.
 * Called once from Program.cs via AddBackendServices().
 */
public static class DependencyInjection
{
    public static IServiceCollection AddBackendServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // MediatR dispatches commands/queries from controllers to handlers
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(LoginCommand).Assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
        });

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
        {
            // Integration tests set UseInMemoryDatabase=true in appsettings
            if (configuration.GetValue<bool>("UseInMemoryDatabase"))
            {
                options.UseInMemoryDatabase(configuration["InMemoryDatabaseName"] ?? "SurveyTests");
                return;
            }

            // Local Docker MySQL on port 3307
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 0)));
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<ISurveyRepository, SurveyRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<ISessionTokenService, JwtService>();

        // Return friendly JSON when request body fails validation (missing fields, wrong types)
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var firstError = context.ModelState.Values
                    .SelectMany(v => v?.Errors ?? [])
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));

                var message = firstError ?? ApiErrorMessages.InvalidInput;
                return new BadRequestObjectResult(new ApiErrorResponse(message));
            };
        });

        return services;
    }
}
