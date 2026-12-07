using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.Common;

public abstract class BaseIntegrationTest : IDisposable
{
    private readonly IServiceScope _scope;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        Context = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
    }

    protected IntegrationTestWebFactory Factory { get; }
    protected HttpClient Client { get; }
    protected AppDbContext Context { get; }

    protected async Task SaveChangesAsync()
    {
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    protected async Task ClearDatabaseAsync()
    {
        await Context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE perfume_notes, photos, perfumes, notes");
        Context.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        Client.Dispose();
        _scope.Dispose();
        GC.SuppressFinalize(this);
    }
}
