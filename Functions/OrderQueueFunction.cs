using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARCRetailFunctionsMain.Functions
{
    public class OrderQueueFunction
    {
        private readonly ILogger<OrderQueueFunction> _logger;

        public OrderQueueFunction(ILogger<OrderQueueFunction> logger)
        {
            _logger = logger;
        }

        [Function("OrderQueueFunction")]
        public void Run([QueueTrigger("order-processing", Connection = "ContainerConnection")] string message)
        {
            _logger.LogInformation($"Queue trigger processed: {message}");
        }
    }
}
