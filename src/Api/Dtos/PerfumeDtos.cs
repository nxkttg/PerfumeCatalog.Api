using Domain.Perfumes;

namespace Api.Dtos;

public record PerfumeDetailsDto(string? Concentration, int? VolumeMl, int? ReleaseYear, string? Longevity)
{
    public static PerfumeDetailsDto FromDomainModel(PerfumeDetails details) =>
        new(details.Concentration, details.VolumeMl, details.ReleaseYear, details.Longevity);

    public PerfumeDetails ToDomainModel() => PerfumeDetails.New(Concentration, VolumeMl, ReleaseYear, Longevity);
}

public record PerfumeDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    PerfumeDetailsDto Details,
    IReadOnlyList<NoteDto> Notes)
{
    public static PerfumeDto FromDomainModel(Perfume perfume) => new(
        perfume.Id.Value,
        perfume.Title,
        perfume.Description,
        perfume.CreatedAt,
        perfume.UpdatedAt,
        PerfumeDetailsDto.FromDomainModel(perfume.Details),
        perfume.Notes
            .Where(link => link.Note is not null)
            .Select(link => NoteDto.FromDomainModel(link.Note!))
            .OrderBy(note => note.Name)
            .ToList());
}

public record CreatePerfumeDto(
    string Title,
    string Description,
    IReadOnlyList<Guid> NoteIds,
    PerfumeDetailsDto? Details);

public record UpdatePerfumeDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<Guid> NoteIds,
    PerfumeDetailsDto? Details);
