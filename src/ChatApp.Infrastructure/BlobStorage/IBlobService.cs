namespace ChatApp.Infrastructure.BlobStorage;

public interface IBlobService
{
    public string UploadAsync(Stream content,
        string fileName,
        string contentType, CancellationToken cancellationToken = default);
}