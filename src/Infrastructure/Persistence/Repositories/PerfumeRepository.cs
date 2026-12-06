using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Perfumes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PerfumeRepository(AppDbContext context) : IPerfumeRepository, IPerfumeQueries
{
    public async Task<Perfume> AddAsync(Perfume perfume, CancellationToken cancellationToken)
    {
        await context.Set<Perfume>().AddAsync(perfume, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return perfume;
    }

    public async Task<Perfume> UpdateAsync(Perfume perfume, CancellationToken cancellationToken)
    {
        context.Set<Perfume>().Update(perfume);
        await context.SaveChangesAsync(cancellationToken);
        return perfume;
    }

    public async Task<Perfume> DeleteAsync(Perfume perfume, CancellationToken cancellationToken)
    {
        context.Set<Perfume>().Remove(perfume);
        await context.SaveChangesAsync(cancellationToken);
        return perfume;
    }

    public async Task<IReadOnlyList<Perfume>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Set<Perfume>()
            .AsNoTracking()
            .Include(x => x.Notes)
            .ThenInclude(x => x.Note)
            .OrderBy(x => x.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Perfume>> GetByIdAsync(PerfumeId id, CancellationToken cancellationToken)
    {
        var entity = await context.Set<Perfume>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null ? Option<Perfume>.None : Option<Perfume>.Some(entity);
    }

    public async Task<Option<Perfume>> GetByIdWithNotesAsync(PerfumeId id, CancellationToken cancellationToken)
    {
        var entity = await context.Set<Perfume>()
            .AsNoTracking()
            .Include(x => x.Notes)
            .ThenInclude(x => x.Note)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null ? Option<Perfume>.None : Option<Perfume>.Some(entity);
    }

    public async Task<Option<Perfume>> GetByTitleAsync(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Set<Perfume>().AsNoTracking().FirstOrDefaultAsync(x => x.Title == title, cancellationToken);
        return entity is null ? Option<Perfume>.None : Option<Perfume>.Some(entity);
    }
}
