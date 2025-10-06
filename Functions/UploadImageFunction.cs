using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace ARCRetailFunctionsMain.Functions
{
    public class UploadImageFunction
    {
        private readonly ILogger<UploadImageFunction> _logger;

        public UploadImageFunction(ILogger<UploadImageFunction> logger)
        {
            _logger = logger;
        }

        [Function("UploadImage")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "upload-image")] HttpRequestData req)
        {
            var connectionString = Environment.GetEnvironmentVariable("ContainerConnection");
            var container = new BlobContainerClient(connectionString, "images");
            await container.CreateIfNotExistsAsync();

            var fileName = Guid.NewGuid().ToString() + ".jpg";

            using var stream = new MemoryStream();
            await req.Body.CopyToAsync(stream);
            stream.Position = 0;

            var blobClient = container.GetBlobClient(fileName);
            await blobClient.UploadAsync(stream, overwrite: true);

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteStringAsync($"File uploaded to {blobClient.Uri}");

            return response;
        }
    }
}
