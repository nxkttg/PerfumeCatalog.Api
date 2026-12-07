using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Notes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;

namespace Api.Tests.Integration;

[Collection(IntegrationTestCollection.Name)]
public class NotesControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Note _existingNote = NotesData.Bergamot();

    public async Task InitializeAsync()
    {
        await Context.Set<Note>().AddAsync(_existingNote);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync() => await ClearDatabaseAsync();

    [Fact]
    public async Task ShouldCreateNote()
    {
        var request = new CreateNoteDto("Vanilla");

        var response = await Client.PostAsJsonAsync("notes", request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await response.Content.ReadFromJsonAsync<NoteDto>();
        dto!.Name.Should().Be("Vanilla");

        var noteId = new NoteId(dto.Id);
        var note = await Context.Set<Note>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == noteId);
        note.Should().NotBeNull();
        note!.Name.Should().Be("Vanilla");
    }

    [Fact]
    public async Task ShouldNotCreateNoteBecauseNameAlreadyExists()
    {
        var request = new CreateNoteDto(_existingNote.Name);

        var response = await Client.PostAsJsonAsync("notes", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreateNoteBecauseNameIsEmpty()
    {
        var request = new CreateNoteDto(string.Empty);

        var response = await Client.PostAsJsonAsync("notes", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldGetNoteById()
    {
        var response = await Client.GetAsync($"notes/{_existingNote.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<NoteDto>();
        dto!.Id.Should().Be(_existingNote.Id.Value);
        dto.Name.Should().Be(_existingNote.Name);
    }

    [Fact]
    public async Task ShouldNotGetNoteBecauseNotFound()
    {
        var response = await Client.GetAsync($"notes/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
