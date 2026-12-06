using Domain.Perfumes;

namespace Application.Common.Interfaces.Repositories;

public interface IPerfumeNoteRepository
{
    Task<IReadOnlyList<PerfumeNote>> GetByPerfumeIdAsync(PerfumeId perfumeId, CancellationToken cancellationToken);
    Task AddRangeAsync(IEnumerable<PerfumeNote> links, CancellationToken cancellationToken);
    Task RemoveRangeAsync(IEnumerable<PerfumeNote> links, CancellationToken cancellationToken);
}
