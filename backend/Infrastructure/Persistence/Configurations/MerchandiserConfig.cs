using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/* EF mapping: merchandisers table + assigned outlet FK */
public class MerchandiserConfig : IEntityTypeConfiguration<Merchandiser>
{
    public void Configure(EntityTypeBuilder<Merchandiser> e)
    {
        e.ToTable("merchandisers");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Username).HasColumnName("username").HasMaxLength(50);
        e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(255);
        e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150);
        e.Property(x => x.Age).HasColumnName("age");
        e.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);
        e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(30);
        e.Property(x => x.AssignedOutletId).HasColumnName("assigned_outlet_id");
        e.Property(x => x.IsActive).HasColumnName("is_active");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.HasOne(x => x.AssignedOutlet).WithMany(o => o.Merchandisers).HasForeignKey(x => x.AssignedOutletId);
    }
}
