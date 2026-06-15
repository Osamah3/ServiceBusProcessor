public class LogicAppService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public LogicAppService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task TriggerAsync(string message)
    {
        var logicAppUrl = _configuration["LogicAppUrl"];
        _logger.LogInformation("Logic App URL loaded: {Url}", _configuration["LogicAppUrl"]);
        var content = new StringContent(message, Encoding.UTF8, "application/json");

        await _httpClient.PostAsync(logicAppUrl, content);
    }
}