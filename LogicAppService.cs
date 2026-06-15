using System.Text;

public class LogicAppService
{
    private readonly HttpClient _httpClient;

    public LogicAppService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task TriggerAsync(string message)
    {
        var content = new StringContent(
            message,
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync(
            "https://prod-30.northcentralus.logic.azure.com:443/workflows/0f0cfbdfcc1048739312abc61f638f69/triggers/When_an_HTTP_request_is_received/paths/invoke?api-version=2016-10-01&sp=%2Ftriggers%2FWhen_an_HTTP_request_is_received%2Frun&sv=1.0&sig=QU1pZx3wmYtgE0DzOBAbX2DRd1PiCmOKFVq207zaNNU",
            content);
        Console.WriteLine($"Logic App response: {response.StatusCode}");

        response.EnsureSuccessStatusCode();
    }
}