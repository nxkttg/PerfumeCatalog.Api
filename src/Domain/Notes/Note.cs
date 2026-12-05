using Domain.Perfumes;

namespace Domain.Notes;

public class Note
{
    public NoteId Id { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    public ICollection<PerfumeNote> Perfumes { get; private set; } = [];

    private Note()
    {
    }

    public static Note New(NoteId id, string name) => new()
    {
        Id = id,
        Name = name,
        CreatedAt = DateTime.UtcNow
    };
}
