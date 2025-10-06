using Azure.Data.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ARCRetailFunctionsMain.Functions
{
    public class AddCustomerFunction
    {
        [Function("AddCustomerFunction")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "add-customer")] HttpRequest req)
        {
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var data = JsonSerializer.Deserialize<CustomerDto>(requestBody);

            if (data == null || string.IsNullOrEmpty(data.Email))
                return new BadRequestObjectResult("Invalid customer data.");

            var connectionString = Environment.GetEnvironmentVariable("ContainerConnection");
            var tableClient = new TableClient(connectionString, "customerprofiles");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity("Customer", data.Email)
            {
                { "Name", data.Name },
                { "Email", data.Email },
                { "CreatedAt", DateTime.UtcNow }
            };

            await tableClient.AddEntityAsync(entity);
            return new OkObjectResult($"Customer {data.Name} added successfully.");
        }
    }

    public class CustomerDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}

