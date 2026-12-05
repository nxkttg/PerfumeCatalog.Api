namespace Domain.Perfumes;

public class PerfumeDetails
{
    public string? Concentration { get; private set; }
    public int? VolumeMl { get; private set; }
    public int? ReleaseYear { get; private set; }
    public string? Longevity { get; private set; }

    private PerfumeDetails()
    {
    }

    public static PerfumeDetails New(string? concentration, int? volumeMl, int? releaseYear, string? longevity) => new()
    {
        Concentration = concentration,
        VolumeMl = volumeMl,
        ReleaseYear = releaseYear,
        Longevity = longevity
    };

    public static PerfumeDetails Empty() => new();
}
