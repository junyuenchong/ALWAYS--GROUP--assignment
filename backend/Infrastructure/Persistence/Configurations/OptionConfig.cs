using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/* EF mapping: answer_options table — unique (question_id, option_key) e.g. one "A" per question */
public class OptionConfig : IEntityTypeConfiguration<Option>
{
    public void Configure(EntityTypeBuilder<Option> e)
    {
        e.ToTable("answer_options");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.QuestionId).HasColumnName("question_id");
        e.Property(x => x.OptionKey).HasColumnName("option_key").HasMaxLength(1);
        e.Property(x => x.OptionText).HasColumnName("option_text").HasMaxLength(255);
        e.Property(x => x.OptionOrder).HasColumnName("option_order");
        e.HasOne(x => x.Question).WithMany(q => q.Options).HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
        e.HasIndex(x => new { x.QuestionId, x.OptionKey }).IsUnique();
    }
}
