using Domain.Photos;

namespace Application.Common.Interfaces.Repositories;

public interface IPhotoRepository
{
    Task<Photo> AddAsync(Photo photo, CancellationToken cancellationToken);
}
