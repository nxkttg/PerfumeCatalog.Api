using Domain.Notes;

namespace Api.Dtos;

public record NoteDto(Guid Id, string Name, DateTime CreatedAt)
{
    public static NoteDto FromDomainModel(Note note) => new(note.Id.Value, note.Name, note.CreatedAt);
}

public record CreateNoteDto(string Name);
