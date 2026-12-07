using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Perfumes;
using Domain.Photos;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;

namespace Api.Tests.Integration;

[Collection(IntegrationTestCollection.Name)]
public class PerfumeImagesTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Perfume _perfume = PerfumesData.BlackOpium();

    public async Task InitializeAsync()
    {
        await Context.Set<Perfume>().AddAsync(_perfume);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync() => await ClearDatabaseAsync();

    [Fact]
    public async Task ShouldUploadImage()
    {
        using var content = CreateImageContent();

        var response = await Client.PostAsync($"perfumes/{_perfume.Id.Value}/images", content);

        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await response.Content.ReadFromJsonAsync<PhotoDto>();
        var photoId = new PhotoId(dto!.Id);

        var photo = await Context.Set<Photo>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == photoId);
        photo.Should().NotBeNull();
        photo!.PerfumeId.Should().Be(_perfume.Id);
        photo.OriginalName.Should().Be("bottle.png");

        Factory.FileStorage.Files.Should().ContainKey($"{_perfume.Id}/{photoId}.png");
    }

    [Fact]
    public async Task ShouldNotUploadImageBecausePerfumeNotFound()
    {
        using var content = CreateImageContent();

        var response = await Client.PostAsync($"perfumes/{Guid.NewGuid()}/images", content);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static MultipartFormDataContent CreateImageContent()
    {
        var file = new ByteArrayContent([137, 80, 78, 71, 1, 2, 3]);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");

        var content = new MultipartFormDataContent();
        content.Add(file, "file", "bottle.png");
        return content;
    }
}
