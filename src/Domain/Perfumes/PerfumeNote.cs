using Domain.Notes;

namespace Domain.Perfumes;

public class PerfumeNote
{
    public PerfumeId PerfumeId { get; private set; } = null!;
    public Perfume? Perfume { get; private set; }

    public NoteId NoteId { get; private set; } = null!;
    public Note? Note { get; private set; }

    private PerfumeNote()
    {
    }

    public static PerfumeNote New(PerfumeId perfumeId, NoteId noteId) => new()
    {
        PerfumeId = perfumeId,
        NoteId = noteId
    };
}
