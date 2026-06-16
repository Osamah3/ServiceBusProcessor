using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

public class LogicAppService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LogicAppService> _logger;
    private string? _logicAppUrl;

    public LogicAppService(HttpClient httpClient, IConfiguration configuration, ILogger<LogicAppService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    private async Task<string> GetLogicAppUrlAsync()
    {
        if (_logicAppUrl != null)
        {
            _logger.LogInformation("Reusing cached Logic App URL.");
            return _logicAppUrl;
        }

        var vaultUrl = _configuration["KeyVaultUrl"];
        var clientId = _configuration["ManagedIdentityClientId"];

        if (string.IsNullOrEmpty(vaultUrl))
        {
            throw new InvalidOperationException("KeyVaultUrl is not configured.");
        }

        _logger.LogInformation("Fetching LogicAppUrl from Key Vault: {VaultUrl}", vaultUrl);

        var credential = new DefaultAzureCredential(
            new DefaultAzureCredentialOptions
            {
                ManagedIdentityClientId = clientId
            });

        var secretClient = new SecretClient(new Uri(vaultUrl), credential);
        var secret = await secretClient.GetSecretAsync("LogicAppUrl");

        _logicAppUrl = secret.Value.Value;

        _logger.LogInformation("Successfully retrieved LogicAppUrl from Key Vault.");

        return _logicAppUrl;
    }

    public async Task TriggerAsync(string message)
    {
        var logicAppUrl = await GetLogicAppUrlAsync();

        _logger.LogInformation("Sending message to Logic App...");

        var content = new StringContent(message, Encoding.UTF8, "application/json");
        await _httpClient.PostAsync(logicAppUrl, content);

        _logger.LogInformation("Message sent to Logic App successfully.");
    }
}