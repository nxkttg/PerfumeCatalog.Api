using Domain.Perfumes;

namespace Domain.Photos;

public class Photo
{
    public PhotoId Id { get; private set; } = null!;
    public string OriginalName { get; private set; } = null!;

    public PerfumeId PerfumeId { get; private set; } = null!;
    public Perfume? Perfume { get; private set; }

    private Photo()
    {
    }

    public static Photo New(PhotoId id, string originalName, PerfumeId perfumeId) => new()
    {
        Id = id,
        OriginalName = originalName,
        PerfumeId = perfumeId
    };

    public string GetFilePath() => $"{PerfumeId}/{Id}{Path.GetExtension(OriginalName)}";
}
