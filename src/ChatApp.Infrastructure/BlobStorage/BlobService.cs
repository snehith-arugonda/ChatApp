using Azure.Storage.Blobs.Models;

namespace ChatApp.Infrastructure.BlobStorage;

public class BlobService(BlobStorageClientFactory blobStorageClientFactory) : IBlobService
{
    public string UploadAsync(Stream content,
        string blobName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var containerClient = blobStorageClientFactory.GetBlobContainerClient();
        var blobClient = containerClient.GetBlobClient(blobName);
        blobClient.UploadAsync(content, new BlobHttpHeaders { ContentType = contentType }, cancellationToken: cancellationToken);
        return blobClient.Uri.ToString();
    }
}