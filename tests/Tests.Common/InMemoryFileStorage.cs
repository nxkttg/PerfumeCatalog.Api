using System.Collections.Concurrent;
using Application.Common.Interfaces;

namespace Tests.Common;

public class InMemoryFileStorage : IFileStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _files = new();

    public IReadOnlyDictionary<string, byte[]> Files => _files;

    public async Task UploadAsync(Stream content, string path, CancellationToken cancellationToken)
    {
        using var memory = new MemoryStream();
        await content.CopyToAsync(memory, cancellationToken);
        _files[path] = memory.ToArray();
    }
}
