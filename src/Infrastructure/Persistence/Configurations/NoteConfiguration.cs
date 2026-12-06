using Domain.Notes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("notes");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new NoteId(x));

        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.HasIndex(x => x.Name).IsUnique();

        builder.Property(x => x.CreatedAt).IsRequired();
    }
}
