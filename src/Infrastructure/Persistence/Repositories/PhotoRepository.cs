using Application.Common.Interfaces.Repositories;
using Domain.Photos;

namespace Infrastructure.Persistence.Repositories;

public class PhotoRepository(AppDbContext context) : IPhotoRepository
{
    public async Task<Photo> AddAsync(Photo photo, CancellationToken cancellationToken)
    {
        await context.Set<Photo>().AddAsync(photo, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return photo;
    }
}
