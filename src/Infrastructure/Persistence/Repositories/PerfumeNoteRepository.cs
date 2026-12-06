using Application.Common.Interfaces.Repositories;
using Domain.Perfumes;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PerfumeNoteRepository(AppDbContext context) : IPerfumeNoteRepository
{
    public async Task<IReadOnlyList<PerfumeNote>> GetByPerfumeIdAsync(PerfumeId perfumeId, CancellationToken cancellationToken)
    {
        return await context.Set<PerfumeNote>()
            .AsNoTracking()
            .Where(x => x.PerfumeId == perfumeId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<PerfumeNote> links, CancellationToken cancellationToken)
    {
        await context.Set<PerfumeNote>().AddRangeAsync(links, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRangeAsync(IEnumerable<PerfumeNote> links, CancellationToken cancellationToken)
    {
        context.Set<PerfumeNote>().RemoveRange(links);
        await context.SaveChangesAsync(cancellationToken);
    }
}
