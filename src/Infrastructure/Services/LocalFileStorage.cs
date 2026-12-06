using Application.Common.Interfaces;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class LocalFileStorage(IOptions<FileStorageSettings> options) : IFileStorage
{
    public async Task UploadAsync(Stream content, string path, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(options.Value.RootPath, path);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
    }
}
