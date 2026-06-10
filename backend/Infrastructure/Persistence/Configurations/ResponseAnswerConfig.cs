using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/*
 * EF mapping: response_answers — one answer per question per submission.
 * Unique index prevents duplicate answers for the same question.
 */
public class ResponseAnswerConfig : IEntityTypeConfiguration<ResponseAnswer>
{
    public void Configure(EntityTypeBuilder<ResponseAnswer> e)
    {
        e.ToTable("response_answers");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.SurveyResponseId).HasColumnName("survey_response_id");
        e.Property(x => x.QuestionId).HasColumnName("question_id");
        e.Property(x => x.OptionId).HasColumnName("answer_option_id");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.HasOne(x => x.SurveyResponse).WithMany(r => r.ResponseAnswers).HasForeignKey(x => x.SurveyResponseId).OnDelete(DeleteBehavior.Cascade);
        e.HasOne(x => x.Question).WithMany(q => q.ResponseAnswers).HasForeignKey(x => x.QuestionId);
        e.HasOne(x => x.Option).WithMany(o => o.ResponseAnswers).HasForeignKey(x => x.OptionId);
        e.HasIndex(x => new { x.SurveyResponseId, x.QuestionId }).IsUnique();
    }
}
