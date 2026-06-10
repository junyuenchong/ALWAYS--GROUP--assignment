using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/*
 * EF Core database context — all tables and IApplicationDbContext for Application layer.
 * Table/column names come from Configurations/*.cs (snake_case MySQL).
 */
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Outlet> Outlets => Set<Outlet>();
    public DbSet<Merchandiser> Merchandisers => Set<Merchandiser>();
    public DbSet<Survey> Surveys => Set<Survey>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Option> Options => Set<Option>();
    public DbSet<Respondent> Respondents => Set<Respondent>();
    public DbSet<SurveyResponse> SurveyResponses => Set<SurveyResponse>();
    public DbSet<ResponseAnswer> ResponseAnswers => Set<ResponseAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Pick up SurveyConfig, QuestionConfig, etc. from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
