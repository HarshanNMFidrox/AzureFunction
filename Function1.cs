using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace EmailAzureFunction
{
    public class Function1
    {
        private readonly ILogger<Function1> _logger;
        private readonly ApiService _apiService;

        public Function1(ILogger<Function1> logger, ApiService apiService)
        {
            _logger = logger;
            _apiService = apiService;
        }

        [Function("SecoreXAPIJob")]
        public async Task Run([TimerTrigger("%ScheduleExpression%")] TimerInfo myTimer)
        {
            _logger.LogInformation($"SecoreX API Azure Function started at: {DateTime.UtcNow}");

            if (myTimer.ScheduleStatus is not null)
            {
                _logger.LogInformation($"Next execution scheduled at: {myTimer.ScheduleStatus.Next}");
            }

            try
            {
                await _apiService.ProcessStoredProcsAsync();
                _logger.LogInformation("All stored procedures executed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while executing stored procedure jobs.");
            }

            _logger.LogInformation($"SecoreX API Azure Function completed at: {DateTime.UtcNow}");
        }
    }
}
