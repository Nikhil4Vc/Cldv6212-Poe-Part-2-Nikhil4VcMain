using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;



namespace ARCRetailFunctionsMain.Functions
{
    public class ProductImageFunction
    {
        private readonly ILogger<ProductImageFunction> _logger;

        public ProductImageFunction(ILogger<ProductImageFunction> logger)
        {
            _logger = logger;
        }

        [Function("ProductImageFunction")]
        public void Run(
            [BlobTrigger("images/{name}", Connection = "ContainerConnection")] Stream blobStream,
            string name)
        {
            _logger.LogInformation(
                $"Blob trigger fired for blob: {name}, Size: {blobStream.Length} Bytes"
            );
        }
    }
}
