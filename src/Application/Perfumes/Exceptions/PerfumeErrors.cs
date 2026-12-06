using Domain.Notes;
using Domain.Perfumes;

namespace Application.Perfumes.Exceptions;

public abstract class PerfumeError(PerfumeId perfumeId, string message)
{
    public PerfumeId PerfumeId { get; } = perfumeId;
    public string Message { get; } = message;
}

public sealed class PerfumeAlreadyExistsError(PerfumeId perfumeId, string title)
    : PerfumeError(perfumeId, $"Perfume with title '{title}' already exists (id: {perfumeId}).");

public sealed class PerfumeNotFoundError(PerfumeId perfumeId)
    : PerfumeError(perfumeId, $"Perfume with id '{perfumeId}' was not found.");

public sealed class PerfumeNotesNotFoundError(PerfumeId perfumeId, IReadOnlyList<NoteId> missingNoteIds)
    : PerfumeError(perfumeId, $"Notes not found: {string.Join(", ", missingNoteIds)}.")
{
    public IReadOnlyList<NoteId> MissingNoteIds { get; } = missingNoteIds;
}

public sealed class UnhandledPerfumeError(PerfumeId perfumeId, Exception exception)
    : PerfumeError(perfumeId, $"Unhandled error for perfume '{perfumeId}': {exception.Message}")
{
    public Exception Exception { get; } = exception;
}
