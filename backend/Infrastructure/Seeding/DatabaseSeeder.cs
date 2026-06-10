using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Seeding;

/*
 * Runs on API startup: apply migrations, then seed demo data if DB is empty.
 * Test login: alice / password123
 */
public static class DatabaseSeeder
{
    public static async Task MigrateAndSeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.MigrateAsync(cancellationToken);
        await SeedAsync(db, passwordHasher, cancellationToken);
    }

    public static async Task SeedAsync(
        AppDbContext db, IPasswordHasher passwordHasher, CancellationToken cancellationToken = default)
    {
        // Skip if already seeded (e.g. restart without wiping DB)
        if (await db.Outlets.AnyAsync(cancellationToken))
            return;

        var outlets = new[]
        {
            new Outlet { Code = "OUT-001", Name = "Central Mall Supermarket", Address = "123 Main Street", City = "Kuala Lumpur", Region = "Central", CreatedAt = DateTime.UtcNow },
            new Outlet { Code = "OUT-002", Name = "North Point Hypermarket", Address = "45 North Avenue", City = "Penang", Region = "North", CreatedAt = DateTime.UtcNow }
        };
        db.Outlets.AddRange(outlets);
        await db.SaveChangesAsync(cancellationToken);

        var merchandisers = new[]
        {
            new Merchandiser { Username = "alice", PasswordHash = passwordHasher.Hash("password123"), FullName = "Alice Tan", Age = 28, Email = "alice@survey.com", Phone = "60123456789", AssignedOutletId = outlets[0].Id, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Merchandiser { Username = "bob", PasswordHash = passwordHasher.Hash("password123"), FullName = "Bob Lee", Age = 32, Email = "bob@survey.com", Phone = "60987654321", AssignedOutletId = outlets[1].Id, IsActive = true, CreatedAt = DateTime.UtcNow }
        };
        db.Merchandisers.AddRange(merchandisers);
        await db.SaveChangesAsync(cancellationToken);

        // Sample survey with 3 questions for mobile demo and integration tests
        var survey = new Survey
        {
            Title = "Customer Product Preference Survey",
            Description = "Understand product preferences and buying behavior",
            IsActive = true,
            CreatedBy = merchandisers[0].Id,
            CreatedAt = DateTime.UtcNow,
            Questions =
            [
                new Question
                {
                    QuestionText = "Do you like to eat chocolate?",
                    QuestionOrder = 1,
                    IsRequired = true,
                    CreatedAt = DateTime.UtcNow,
                    Options =
                    [
                        new Option { OptionKey = "A", OptionText = "Yes", OptionOrder = 1 },
                        new Option { OptionKey = "B", OptionText = "No", OptionOrder = 2 }
                    ]
                },
                new Question
                {
                    QuestionText = "How often do you shop at this supermarket?",
                    QuestionOrder = 2,
                    IsRequired = true,
                    CreatedAt = DateTime.UtcNow,
                    Options =
                    [
                        new Option { OptionKey = "A", OptionText = "Daily", OptionOrder = 1 },
                        new Option { OptionKey = "B", OptionText = "Weekly", OptionOrder = 2 },
                        new Option { OptionKey = "C", OptionText = "Monthly", OptionOrder = 3 },
                        new Option { OptionKey = "D", OptionText = "Rarely", OptionOrder = 4 }
                    ]
                },
                new Question
                {
                    QuestionText = "Which product category do you buy most often?",
                    QuestionOrder = 3,
                    IsRequired = true,
                    CreatedAt = DateTime.UtcNow,
                    Options =
                    [
                        new Option { OptionKey = "A", OptionText = "Fresh Produce", OptionOrder = 1 },
                        new Option { OptionKey = "B", OptionText = "Dairy & Frozen", OptionOrder = 2 },
                        new Option { OptionKey = "C", OptionText = "Snacks & Beverages", OptionOrder = 3 },
                        new Option { OptionKey = "D", OptionText = "Household Items", OptionOrder = 4 }
                    ]
                }
            ]
        };

        db.Surveys.Add(survey);
        await db.SaveChangesAsync(cancellationToken);
    }
}
