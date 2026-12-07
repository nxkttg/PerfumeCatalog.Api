using Domain.Notes;

namespace Tests.Data;

public static class NotesData
{
    public static Note Bergamot() => Note.New(NoteId.New(), "Bergamot");
    public static Note Vanilla() => Note.New(NoteId.New(), "Vanilla");
    public static Note Sandalwood() => Note.New(NoteId.New(), "Sandalwood");
}
