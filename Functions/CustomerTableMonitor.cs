using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Abstractions;
using Microsoft.Extensions.Logging;
using System;

namespace ARCRetailFunctionsMain.Functions
{
    public class CustomerTableMonitor
    {
        private readonly ILogger<CustomerTableMonitor> _logger;

        public CustomerTableMonitor(ILogger<CustomerTableMonitor> logger)
        {
            _logger = logger;
        }

        [Function("CustomerTableMonitor")]
        public void Run([TimerTrigger("0 */5 * * * *")] MyInfo myTimer)
        {
            var connectionString = Environment.GetEnvironmentVariable("ContainerConnection");
            var tableClient = new TableClient(connectionString, "customerprofiles");

            var entities = tableClient.Query<Azure.Data.Tables.TableEntity>();

            foreach (var entity in entities)
            {
                string name = entity.ContainsKey("Name") ? entity["Name"].ToString() : "Unknown";
                string email = entity.ContainsKey("Email") ? entity["Email"].ToString() : "Unknown";

                _logger.LogInformation($"Customer found: {name}, Email: {email}");
            }
        }
    }

    // Helper classes for TimerTrigger binding in isolated worker
    public class MyInfo
    {
        public MyScheduleStatus ScheduleStatus { get; set; }
    }

    public class MyScheduleStatus
    {
        public DateTime Last { get; set; }
        public DateTime Next { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
