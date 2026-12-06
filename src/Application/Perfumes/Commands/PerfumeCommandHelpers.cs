using Application.Common.Interfaces.Queries;
using Application.Perfumes.Exceptions;
using Domain.Notes;
using Domain.Perfumes;
using LanguageExt;
using static LanguageExt.Prelude;

namespace Application.Perfumes.Commands;

internal static class PerfumeCommandHelpers
{
    public static async Task<Either<PerfumeError, IReadOnlyList<NoteId>>> EnsureNotesExistAsync(
        this INoteQueries noteQueries,
        PerfumeId perfumeId,
        IEnumerable<Guid> noteIds,
        CancellationToken cancellationToken)
    {
        var requestedIds = noteIds.Distinct().Select(id => new NoteId(id)).ToList();
        var foundNotes = await noteQueries.GetByIdsAsync(requestedIds, cancellationToken);
        var foundIds = new System.Collections.Generic.HashSet<NoteId>(foundNotes.Select(n => n.Id));
        var missingIds = requestedIds.Where(id => !foundIds.Contains(id)).ToList();

        return missingIds.Count == 0
            ? Right<PerfumeError, IReadOnlyList<NoteId>>(requestedIds)
            : Left<PerfumeError, IReadOnlyList<NoteId>>(new PerfumeNotesNotFoundError(perfumeId, missingIds));
    }

    public static PerfumeDetails ToDetails(this PerfumeDetails? details) => details ?? PerfumeDetails.Empty();
}
