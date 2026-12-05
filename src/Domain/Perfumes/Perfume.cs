using Domain.Photos;

namespace Domain.Perfumes;

public class Perfume
{
    public PerfumeId Id { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public PerfumeDetails Details { get; private set; } = null!;

    public ICollection<PerfumeNote> Notes { get; private set; } = [];
    public ICollection<Photo> Photos { get; private set; } = [];

    private Perfume()
    {
    }

    public static Perfume New(PerfumeId id, string title, string description, PerfumeDetails details) => new()
    {
        Id = id,
        Title = title,
        Description = description,
        Details = details,
        CreatedAt = DateTime.UtcNow
    };

    public void UpdateDetails(string title, string description, PerfumeDetails details)
    {
        Title = title;
        Description = description;
        Details = details;
        UpdatedAt = DateTime.UtcNow;
    }
}
