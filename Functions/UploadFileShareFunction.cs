using Azure.Storage.Files.Shares;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARCRetailFunctionsMain.Functions
{
    public class UploadFileShareFunction
    {
        [Function("UploadFileShareFunction")]
        public async Task<IActionResult> Run(
           [HttpTrigger(AuthorizationLevel.Function, "post", Route = "upload-file")] HttpRequest req)
        {
            var file = req.Form.Files["file"];
            if (file == null || file.Length == 0)
                return new BadRequestObjectResult("No file uploaded.");

            var connectionString = Environment.GetEnvironmentVariable("ContainerConnection");
            var shareClient = new ShareClient(connectionString, "contracts");
            await shareClient.CreateIfNotExistsAsync();

            var directoryClient = shareClient.GetRootDirectoryClient();
            var fileClient = directoryClient.GetFileClient(file.FileName);

            using var stream = file.OpenReadStream();
            await fileClient.CreateAsync(stream.Length);
            await fileClient.UploadAsync(stream);

            return new OkObjectResult($"File {file.FileName} uploaded successfully to Azure File Share.");
        }
    }
}

