using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.ServiceBus;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace ServiceBusProcessor;

public class ServiceBusTriggerFunction
{
	private readonly ILogger<ServiceBusTriggerFunction> _logger;
    private readonly LogicAppService _logicAppService;

    public ServiceBusTriggerFunction(ILogger<ServiceBusTriggerFunction> logger, LogicAppService logicAppService)
	{
		_logger = logger;
        _logicAppService = logicAppService;
    }

	[Function("ServiceBusTriggerFunction")]
	public async Task Run([ServiceBusTrigger("csv-queue",Connection = "ServiceBusConnectionString")] string message)
	{
		_logger.LogInformation("Received message: {Message}",message);
        await _logicAppService.TriggerAsync(message);
    }
}