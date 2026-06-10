using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/* EF mapping: respondents table — shopper demographics */
public class RespondentConfig : IEntityTypeConfiguration<Respondent>
{
    public void Configure(EntityTypeBuilder<Respondent> e)
    {
        e.ToTable("respondents");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150);
        e.Property(x => x.Age).HasColumnName("age");
        e.Property(x => x.Gender).HasColumnName("gender").HasMaxLength(20);
        e.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);
        e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(30);
        e.Property(x => x.Occupation).HasColumnName("occupation").HasMaxLength(100);
        e.Property(x => x.IncomeRange).HasColumnName("income_range").HasMaxLength(50);
        e.Property(x => x.ResidenceArea).HasColumnName("residence_area").HasMaxLength(150);
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
    }
}
