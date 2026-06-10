using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/* EF mapping: outlets table — store locations */
public class OutletConfig : IEntityTypeConfiguration<Outlet>
{
    public void Configure(EntityTypeBuilder<Outlet> e)
    {
        e.ToTable("outlets");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20);
        e.Property(x => x.Name).HasColumnName("name").HasMaxLength(150);
        e.Property(x => x.Address).HasColumnName("address").HasMaxLength(255);
        e.Property(x => x.City).HasColumnName("city").HasMaxLength(100);
        e.Property(x => x.Region).HasColumnName("region").HasMaxLength(100);
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
    }
}
