using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;

namespace ChatApp.Infrastructure.BlobStorage;

public class BlobStorageClientFactory
{
    private readonly BlobContainerClient _blobContainerClient;

    public BlobStorageClientFactory(IConfiguration  configuration)
    {
        var connectionString = configuration["BlobStorage:ConnectionString"];
        var containerName = configuration["BlobStorage:Container"];

        var serviceClient = new BlobServiceClient(connectionString);
        _blobContainerClient = serviceClient.GetBlobContainerClient(containerName);
        _blobContainerClient.CreateIfNotExists();
    }
    
    public BlobContainerClient GetBlobContainerClient()
    {
        return _blobContainerClient;
    }
}