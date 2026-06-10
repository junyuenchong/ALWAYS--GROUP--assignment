using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/* EF mapping: survey_responses — one row per completed interview */
public class SurveyResponseConfig : IEntityTypeConfiguration<SurveyResponse>
{
    public void Configure(EntityTypeBuilder<SurveyResponse> e)
    {
        e.ToTable("survey_responses");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.SurveyId).HasColumnName("survey_id");
        e.Property(x => x.RespondentId).HasColumnName("respondent_id");
        e.Property(x => x.MerchandiserId).HasColumnName("merchandiser_id");
        e.Property(x => x.OutletId).HasColumnName("outlet_id");
        e.Property(x => x.SurveyDate).HasColumnName("survey_date");
        e.Property(x => x.Notes).HasColumnName("notes");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.HasOne(x => x.Survey).WithMany(s => s.SurveyResponses).HasForeignKey(x => x.SurveyId);
        e.HasOne(x => x.Respondent).WithMany(r => r.SurveyResponses).HasForeignKey(x => x.RespondentId);
        e.HasOne(x => x.Merchandiser).WithMany(m => m.SurveyResponses).HasForeignKey(x => x.MerchandiserId);
        e.HasOne(x => x.Outlet).WithMany(o => o.SurveyResponses).HasForeignKey(x => x.OutletId);

        // FK index on survey_id (MySQL requires this separate from the composite report index)
        e.HasIndex(x => x.SurveyId);

        // Composite index for report queries: filter by survey + date range + optional outlet
        e.HasIndex(x => new { x.SurveyId, x.SurveyDate, x.OutletId })
            .HasDatabaseName("IX_survey_responses_survey_id_survey_date_outlet_id");
    }
}
