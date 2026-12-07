using Domain.Photos;

namespace Api.Dtos;

public record PhotoDto(Guid Id, string OriginalName, Guid PerfumeId, string Path)
{
    public static PhotoDto FromDomainModel(Photo photo) =>
        new(photo.Id.Value, photo.OriginalName, photo.PerfumeId.Value, photo.GetFilePath());
}
