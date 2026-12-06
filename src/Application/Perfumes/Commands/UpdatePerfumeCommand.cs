using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Perfumes.Exceptions;
using Domain.Notes;
using Domain.Perfumes;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Perfumes.Commands;

public record UpdatePerfumeCommand : IRequest<Either<PerfumeError, Perfume>>
{
    public required Guid PerfumeId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> NoteIds { get; init; }
    public PerfumeDetails? Details { get; init; }
}

public class UpdatePerfumeCommandHandler(
    IPerfumeRepository perfumeRepository,
    IPerfumeNoteRepository perfumeNoteRepository,
    IPerfumeQueries perfumeQueries,
    INoteQueries noteQueries,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePerfumeCommand, Either<PerfumeError, Perfume>>
{
    public async Task<Either<PerfumeError, Perfume>> Handle(UpdatePerfumeCommand request, CancellationToken cancellationToken)
    {
        var perfumeId = new PerfumeId(request.PerfumeId);

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await FindPerfume(perfumeId, request, cancellationToken);

            await result.Match(
                Right: _ => transaction.CommitAsync(cancellationToken),
                Left: _ => transaction.RollbackAsync(cancellationToken));

            return result;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Left<PerfumeError, Perfume>(new UnhandledPerfumeError(perfumeId, exception));
        }
    }

    private async Task<Either<PerfumeError, Perfume>> FindPerfume(
        PerfumeId perfumeId,
        UpdatePerfumeCommand request,
        CancellationToken cancellationToken)
    {
        var perfume = await perfumeQueries.GetByIdAsync(perfumeId, cancellationToken);

        return await perfume.Match(
            Some: p => CheckTitle(p, request, cancellationToken),
            None: () => Task.FromResult(Left<PerfumeError, Perfume>(new PerfumeNotFoundError(perfumeId))));
    }

    private async Task<Either<PerfumeError, Perfume>> CheckTitle(
        Perfume perfume,
        UpdatePerfumeCommand request,
        CancellationToken cancellationToken)
    {
        var sameTitle = await perfumeQueries.GetByTitleAsync(request.Title, cancellationToken);

        return await sameTitle.Match(
            Some: other => other.Id == perfume.Id
                ? CheckNotes(perfume, request, cancellationToken)
                : Task.FromResult(Left<PerfumeError, Perfume>(new PerfumeAlreadyExistsError(other.Id, other.Title))),
            None: () => CheckNotes(perfume, request, cancellationToken));
    }

    private async Task<Either<PerfumeError, Perfume>> CheckNotes(
        Perfume perfume,
        UpdatePerfumeCommand request,
        CancellationToken cancellationToken)
    {
        var notes = await noteQueries.EnsureNotesExistAsync(perfume.Id, request.NoteIds, cancellationToken);

        return await notes.Match(
            Right: noteIds => ApplyUpdate(perfume, request, noteIds, cancellationToken),
            Left: error => Task.FromResult(Left<PerfumeError, Perfume>(error)));
    }

    private async Task<Either<PerfumeError, Perfume>> ApplyUpdate(
        Perfume perfume,
        UpdatePerfumeCommand request,
        IReadOnlyList<NoteId> noteIds,
        CancellationToken cancellationToken)
    {
        perfume.UpdateDetails(request.Title, request.Description, request.Details.ToDetails());
        await perfumeRepository.UpdateAsync(perfume, cancellationToken);

        var existingLinks = await perfumeNoteRepository.GetByPerfumeIdAsync(perfume.Id, cancellationToken);
        var existingNoteIds = new System.Collections.Generic.HashSet<NoteId>(existingLinks.Select(l => l.NoteId));
        var requestedNoteIds = new System.Collections.Generic.HashSet<NoteId>(noteIds);

        var linksToRemove = existingLinks.Where(l => !requestedNoteIds.Contains(l.NoteId)).ToList();
        var linksToAdd = requestedNoteIds
            .Where(id => !existingNoteIds.Contains(id))
            .Select(id => PerfumeNote.New(perfume.Id, id))
            .ToList();

        await perfumeNoteRepository.RemoveRangeAsync(linksToRemove, cancellationToken);
        await perfumeNoteRepository.AddRangeAsync(linksToAdd, cancellationToken);

        return Right<PerfumeError, Perfume>(perfume);
    }
}

public class UpdatePerfumeCommandValidator : AbstractValidator<UpdatePerfumeCommand>
{
    public UpdatePerfumeCommandValidator()
    {
        RuleFor(x => x.PerfumeId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().Length(3, 255);
        RuleFor(x => x.Description).NotEmpty().Length(3, 500);
        RuleFor(x => x.NoteIds).NotEmpty();
        RuleForEach(x => x.NoteIds).NotEmpty();
    }
}
