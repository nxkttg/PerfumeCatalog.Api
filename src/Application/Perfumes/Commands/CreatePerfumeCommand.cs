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

public record CreatePerfumeCommand : IRequest<Either<PerfumeError, Perfume>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> NoteIds { get; init; }
    public PerfumeDetails? Details { get; init; }
}

public class CreatePerfumeCommandHandler(
    IPerfumeRepository perfumeRepository,
    IPerfumeNoteRepository perfumeNoteRepository,
    IPerfumeQueries perfumeQueries,
    INoteQueries noteQueries,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreatePerfumeCommand, Either<PerfumeError, Perfume>>
{
    public async Task<Either<PerfumeError, Perfume>> Handle(CreatePerfumeCommand request, CancellationToken cancellationToken)
    {
        var existingPerfume = await perfumeQueries.GetByTitleAsync(request.Title, cancellationToken);

        return await existingPerfume.Match(
            Some: perfume => Task.FromResult(Left<PerfumeError, Perfume>(new PerfumeAlreadyExistsError(perfume.Id, perfume.Title))),
            None: () => CheckNotesAndCreate(request, cancellationToken));
    }

    private async Task<Either<PerfumeError, Perfume>> CheckNotesAndCreate(CreatePerfumeCommand request, CancellationToken cancellationToken)
    {
        var perfumeId = PerfumeId.New();
        var notes = await noteQueries.EnsureNotesExistAsync(perfumeId, request.NoteIds, cancellationToken);

        return await notes.Match(
            Right: noteIds => CreateEntity(perfumeId, request, noteIds, cancellationToken),
            Left: error => Task.FromResult(Left<PerfumeError, Perfume>(error)));
    }

    private async Task<Either<PerfumeError, Perfume>> CreateEntity(
        PerfumeId perfumeId,
        CreatePerfumeCommand request,
        IReadOnlyList<NoteId> noteIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var perfume = Perfume.New(perfumeId, request.Title, request.Description, request.Details.ToDetails());
            await perfumeRepository.AddAsync(perfume, cancellationToken);

            var links = noteIds.Select(noteId => PerfumeNote.New(perfumeId, noteId)).ToList();
            await perfumeNoteRepository.AddRangeAsync(links, cancellationToken);

            await emailSendingService.SendEmailAsync(
                "New perfume in catalog",
                $"Perfume '{perfume.Title}' was added to the catalog.",
                cancellationToken);

            return Right<PerfumeError, Perfume>(perfume);
        }
        catch (Exception exception)
        {
            return Left<PerfumeError, Perfume>(new UnhandledPerfumeError(perfumeId, exception));
        }
    }
}

public class CreatePerfumeCommandValidator : AbstractValidator<CreatePerfumeCommand>
{
    public CreatePerfumeCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().Length(3, 255);
        RuleFor(x => x.Description).NotEmpty().Length(3, 500);
        RuleFor(x => x.NoteIds).NotEmpty();
        RuleForEach(x => x.NoteIds).NotEmpty();
    }
}
