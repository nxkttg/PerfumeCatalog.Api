using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Notes;
using Domain.Perfumes;
using Domain.Photos;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;

namespace Api.Tests.Integration;

[Collection(IntegrationTestCollection.Name)]
public class PerfumesControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Note _bergamot = NotesData.Bergamot();
    private readonly Note _vanilla = NotesData.Vanilla();
    private readonly Note _sandalwood = NotesData.Sandalwood();
    private readonly Perfume _existingPerfume = PerfumesData.BaccaratRouge();

    public async Task InitializeAsync()
    {
        await Context.Set<Note>().AddRangeAsync(_bergamot, _vanilla, _sandalwood);
        await Context.Set<Perfume>().AddAsync(_existingPerfume);
        await Context.Set<PerfumeNote>().AddRangeAsync(
            PerfumesData.Link(_existingPerfume, _bergamot),
            PerfumesData.Link(_existingPerfume, _vanilla));
        await SaveChangesAsync();
    }

    public async Task DisposeAsync() => await ClearDatabaseAsync();

    [Fact]
    public async Task ShouldGetAllPerfumesWithNotes()
    {
        var response = await Client.GetAsync("perfumes");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var perfumes = await response.Content.ReadFromJsonAsync<List<PerfumeDto>>();
        var perfume = perfumes!.Single(p => p.Id == _existingPerfume.Id.Value);
        perfume.Notes.Select(n => n.Id).Should().BeEquivalentTo(new[] { _bergamot.Id.Value, _vanilla.Id.Value });
    }

    [Fact]
    public async Task ShouldCreatePerfume()
    {
        var request = new CreatePerfumeDto(
            "Black Opium",
            "Sweet gourmand fragrance with coffee and vanilla.",
            [_vanilla.Id.Value, _sandalwood.Id.Value],
            new PerfumeDetailsDto("EDP", 50, 2014, "Moderate"));

        var response = await Client.PostAsJsonAsync("perfumes", request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await response.Content.ReadFromJsonAsync<PerfumeDto>();
        var perfumeId = new PerfumeId(dto!.Id);

        var perfume = await Context.Set<Perfume>().AsNoTracking().FirstAsync(x => x.Id == perfumeId);
        perfume.Title.Should().Be(request.Title);
        perfume.Description.Should().Be(request.Description);
        perfume.Details.Concentration.Should().Be("EDP");
        perfume.Details.VolumeMl.Should().Be(50);
        perfume.Details.ReleaseYear.Should().Be(2014);

        var links = await Context.Set<PerfumeNote>().AsNoTracking().Where(x => x.PerfumeId == perfumeId).ToListAsync();
        links.Select(x => x.NoteId).Should().BeEquivalentTo(new[] { _vanilla.Id, _sandalwood.Id });

        Factory.EmailSendingService.SentEmails.Should().Contain(e => e.Body.Contains(request.Title));
    }

    [Fact]
    public async Task ShouldNotCreatePerfumeBecauseNoteNotFound()
    {
        var missingNoteId = Guid.NewGuid();
        var request = new CreatePerfumeDto("Black Opium", "Sweet gourmand fragrance.", [_vanilla.Id.Value, missingNoteId], null);

        var response = await Client.PostAsJsonAsync("perfumes", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missingNoteId.ToString());
    }

    [Fact]
    public async Task ShouldNotCreatePerfumeBecauseTitleAlreadyExists()
    {
        var request = new CreatePerfumeDto(_existingPerfume.Title, "Some description.", [_vanilla.Id.Value], null);

        var response = await Client.PostAsJsonAsync("perfumes", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreatePerfumeBecauseInputIsInvalid()
    {
        var request = new CreatePerfumeDto("ab", "", [], null);

        var response = await Client.PostAsJsonAsync("perfumes", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdatePerfume()
    {
        var request = new UpdatePerfumeDto(
            _existingPerfume.Id.Value,
            "Baccarat Rouge 540 Extrait",
            "More intense version of the original.",
            [_vanilla.Id.Value, _sandalwood.Id.Value],
            new PerfumeDetailsDto("Extrait", 70, 2017, "Very long-lasting"));

        var response = await Client.PutAsJsonAsync("perfumes", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var perfume = await Context.Set<Perfume>().AsNoTracking().FirstAsync(x => x.Id == _existingPerfume.Id);
        perfume.Title.Should().Be(request.Title);
        perfume.Description.Should().Be(request.Description);
        perfume.Details.Concentration.Should().Be("Extrait");
        perfume.UpdatedAt.Should().NotBeNull();

        var links = await Context.Set<PerfumeNote>().AsNoTracking().Where(x => x.PerfumeId == _existingPerfume.Id).ToListAsync();
        links.Select(x => x.NoteId).Should().BeEquivalentTo(new[] { _vanilla.Id, _sandalwood.Id });
        links.Should().NotContain(x => x.NoteId == _bergamot.Id);
    }

    [Fact]
    public async Task ShouldNotUpdatePerfumeBecauseNoteNotFound()
    {
        var request = new UpdatePerfumeDto(
            _existingPerfume.Id.Value,
            _existingPerfume.Title,
            _existingPerfume.Description,
            [Guid.NewGuid()],
            null);

        var response = await Client.PutAsJsonAsync("perfumes", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var links = await Context.Set<PerfumeNote>().AsNoTracking().Where(x => x.PerfumeId == _existingPerfume.Id).ToListAsync();
        links.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldNotUpdatePerfumeBecausePerfumeNotFound()
    {
        var request = new UpdatePerfumeDto(Guid.NewGuid(), "Unknown perfume", "Some description.", [_vanilla.Id.Value], null);

        var response = await Client.PutAsJsonAsync("perfumes", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeletePerfume()
    {
        await Context.Set<Photo>().AddAsync(PerfumesData.Photo(_existingPerfume));
        await SaveChangesAsync();

        var response = await Client.DeleteAsync($"perfumes/{_existingPerfume.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Context.Set<Perfume>().AnyAsync(x => x.Id == _existingPerfume.Id)).Should().BeFalse();
        (await Context.Set<PerfumeNote>().AnyAsync(x => x.PerfumeId == _existingPerfume.Id)).Should().BeFalse();
        (await Context.Set<Photo>().AnyAsync(x => x.PerfumeId == _existingPerfume.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotDeletePerfumeBecauseNotFound()
    {
        var response = await Client.DeleteAsync($"perfumes/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
