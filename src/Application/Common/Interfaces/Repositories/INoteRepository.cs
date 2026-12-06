using Domain.Notes;

namespace Application.Common.Interfaces.Repositories;

public interface INoteRepository
{
    Task<Note> AddAsync(Note note, CancellationToken cancellationToken);
}
