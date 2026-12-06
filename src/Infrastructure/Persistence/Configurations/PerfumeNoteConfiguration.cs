using Domain.Notes;
using Domain.Perfumes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class PerfumeNoteConfiguration : IEntityTypeConfiguration<PerfumeNote>
{
    public void Configure(EntityTypeBuilder<PerfumeNote> builder)
    {
        builder.ToTable("perfume_notes");

        builder.HasKey(x => new { x.PerfumeId, x.NoteId });

        builder.Property(x => x.PerfumeId).HasConversion(x => x.Value, x => new PerfumeId(x));
        builder.Property(x => x.NoteId).HasConversion(x => x.Value, x => new NoteId(x));

        builder.HasOne(x => x.Perfume)
            .WithMany(x => x.Notes)
            .HasForeignKey(x => x.PerfumeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Note)
            .WithMany(x => x.Perfumes)
            .HasForeignKey(x => x.NoteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
