using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Notes.Exceptions;
using Domain.Notes;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Notes.Commands;

public record CreateNoteCommand : IRequest<Either<NoteError, Note>>
{
    public required string Name { get; init; }
}

public class CreateNoteCommandHandler(
    INoteRepository noteRepository,
    INoteQueries noteQueries)
    : IRequestHandler<CreateNoteCommand, Either<NoteError, Note>>
{
    public async Task<Either<NoteError, Note>> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        var existingNote = await noteQueries.GetByNameAsync(request.Name, cancellationToken);

        return await existingNote.Match(
            Some: note => Task.FromResult(Left<NoteError, Note>(new NoteAlreadyExistsError(note.Id, note.Name))),
            None: () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<NoteError, Note>> CreateEntity(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        var noteId = NoteId.New();

        try
        {
            var note = Note.New(noteId, request.Name);
            var created = await noteRepository.AddAsync(note, cancellationToken);
            return Right<NoteError, Note>(created);
        }
        catch (Exception exception)
        {
            return Left<NoteError, Note>(new UnhandledNoteError(noteId, exception));
        }
    }
}

public class CreateNoteCommandValidator : AbstractValidator<CreateNoteCommand>
{
    public CreateNoteCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
    }
}
