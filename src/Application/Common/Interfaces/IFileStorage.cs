namespace Application.Common.Interfaces;

public interface IFileStorage
{
    Task UploadAsync(Stream content, string path, CancellationToken cancellationToken);
}
