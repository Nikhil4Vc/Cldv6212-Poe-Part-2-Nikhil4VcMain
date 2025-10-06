using Azure.Storage.Queues;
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
    public class SendQueueMessageFunction
    {
        [Function("SendQueueMessageFunction")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "send-message")] HttpRequest req)
        {
            string message = await new StreamReader(req.Body).ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(message))
                return new BadRequestObjectResult("Message cannot be empty.");

            var connectionString = Environment.GetEnvironmentVariable("ContainerConnection");
            var queueClient = new QueueClient(connectionString, "order-processing");
            await queueClient.CreateIfNotExistsAsync();

            await queueClient.SendMessageAsync(message);
            return new OkObjectResult($"Message sent to queue: {message}");
        }
    }
}
  
