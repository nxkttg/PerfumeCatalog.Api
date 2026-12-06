using Domain.Notes;

namespace Application.Notes.Exceptions;

public abstract class NoteError(NoteId noteId, string message)
{
    public NoteId NoteId { get; } = noteId;
    public string Message { get; } = message;
}

public sealed class NoteAlreadyExistsError(NoteId noteId, string name)
    : NoteError(noteId, $"Note with name '{name}' already exists (id: {noteId}).");

public sealed class NoteNotFoundError(NoteId noteId)
    : NoteError(noteId, $"Note with id '{noteId}' was not found.");

public sealed class UnhandledNoteError(NoteId noteId, Exception exception)
    : NoteError(noteId, $"Unhandled error for note '{noteId}': {exception.Message}")
{
    public Exception Exception { get; } = exception;
}
