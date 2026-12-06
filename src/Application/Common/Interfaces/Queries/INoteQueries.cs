using Domain.Notes;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface INoteQueries
{
    Task<IReadOnlyList<Note>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<Note>> GetByIdAsync(NoteId id, CancellationToken cancellationToken);
    Task<Option<Note>> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Note>> GetByIdsAsync(IReadOnlyCollection<NoteId> ids, CancellationToken cancellationToken);
}
