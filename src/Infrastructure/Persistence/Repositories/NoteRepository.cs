using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Notes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class NoteRepository(AppDbContext context) : INoteRepository, INoteQueries
{
    public async Task<Note> AddAsync(Note note, CancellationToken cancellationToken)
    {
        await context.Set<Note>().AddAsync(note, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }

    public async Task<IReadOnlyList<Note>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Set<Note>().AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);
    }

    public async Task<Option<Note>> GetByIdAsync(NoteId id, CancellationToken cancellationToken)
    {
        var entity = await context.Set<Note>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null ? Option<Note>.None : Option<Note>.Some(entity);
    }

    public async Task<Option<Note>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Set<Note>().AsNoTracking().FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        return entity is null ? Option<Note>.None : Option<Note>.Some(entity);
    }

    public async Task<IReadOnlyList<Note>> GetByIdsAsync(IReadOnlyCollection<NoteId> ids, CancellationToken cancellationToken)
    {
        var idList = ids.ToList();
        return await context.Set<Note>().AsNoTracking().Where(x => idList.Contains(x.Id)).ToListAsync(cancellationToken);
    }
}
