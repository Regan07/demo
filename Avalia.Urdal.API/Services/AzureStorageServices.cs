using Azure.Storage.Blobs;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class AzureStorageServices
    {

        public async Task CreateFolder(string name)
        {
            string connectionString = "";
            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            //blobServiceClient.get
            BlobContainerClient containerClient = await blobServiceClient.CreateBlobContainerAsync(name);
            //containerClient.
        }
    }
}
