using Domain.Perfumes;

namespace Application.Common.Interfaces.Repositories;

public interface IPerfumeRepository
{
    Task<Perfume> AddAsync(Perfume perfume, CancellationToken cancellationToken);
    Task<Perfume> UpdateAsync(Perfume perfume, CancellationToken cancellationToken);
    Task<Perfume> DeleteAsync(Perfume perfume, CancellationToken cancellationToken);
}
