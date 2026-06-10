using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/* EF mapping: questions table — cascade delete when survey removed */
public class QuestionConfig : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> e)
    {
        e.ToTable("questions");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.SurveyId).HasColumnName("survey_id");
        e.Property(x => x.QuestionText).HasColumnName("question_text");
        e.Property(x => x.QuestionOrder).HasColumnName("question_order");
        e.Property(x => x.IsRequired).HasColumnName("is_required");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.HasOne(x => x.Survey).WithMany(s => s.Questions).HasForeignKey(x => x.SurveyId).OnDelete(DeleteBehavior.Cascade);
    }
}
