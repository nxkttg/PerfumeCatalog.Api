using Domain.Perfumes;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IPerfumeQueries
{
    Task<IReadOnlyList<Perfume>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<Perfume>> GetByIdAsync(PerfumeId id, CancellationToken cancellationToken);
    Task<Option<Perfume>> GetByIdWithNotesAsync(PerfumeId id, CancellationToken cancellationToken);
    Task<Option<Perfume>> GetByTitleAsync(string title, CancellationToken cancellationToken);
}
