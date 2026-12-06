using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var connectionString = serviceProvider.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<NoteRepository>();
        services.AddScoped<INoteRepository>(sp => sp.GetRequiredService<NoteRepository>());
        services.AddScoped<INoteQueries>(sp => sp.GetRequiredService<NoteRepository>());

        services.AddScoped<PerfumeRepository>();
        services.AddScoped<IPerfumeRepository>(sp => sp.GetRequiredService<PerfumeRepository>());
        services.AddScoped<IPerfumeQueries>(sp => sp.GetRequiredService<PerfumeRepository>());

        services.AddScoped<IPerfumeNoteRepository, PerfumeNoteRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();

        services.Configure<FileStorageSettings>(configuration.GetSection(FileStorageSettings.SectionName));
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IEmailSendingService, EmailSendingServiceStub>();

        return services;
    }
}
