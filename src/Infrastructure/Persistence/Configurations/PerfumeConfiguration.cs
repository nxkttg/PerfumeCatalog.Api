using Domain.Perfumes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class PerfumeConfiguration : IEntityTypeConfiguration<Perfume>
{
    public void Configure(EntityTypeBuilder<Perfume> builder)
    {
        builder.ToTable("perfumes");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new PerfumeId(x));

        builder.Property(x => x.Title).IsRequired().HasMaxLength(255);
        builder.HasIndex(x => x.Title).IsUnique();

        builder.Property(x => x.Description).IsRequired().HasMaxLength(500);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired(false);

        builder.OwnsOne(x => x.Details, details => details.ToJson("details"));
        builder.Navigation(x => x.Details).IsRequired();
    }
}
