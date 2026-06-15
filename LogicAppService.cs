using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

public class LogicAppService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LogicAppService> _logger;


    public LogicAppService(HttpClient httpClient, IConfiguration configuration, ILogger<LogicAppService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task TriggerAsync(string message)
    {
        var logicAppUrl = _configuration["LogicAppUrl"];
        _logger.LogInformation("Logic App URL loaded: {Url}", _configuration["LogicAppUrl"]);
        var content = new StringContent(message, Encoding.UTF8, "application/json");

        await _httpClient.PostAsync(logicAppUrl, content);
    }
}