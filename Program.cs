using Azure.Core;
using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;
        var clientId = configuration["ManagedIdentityClientId"];

        TokenCredential credential;
        if (string.IsNullOrEmpty(clientId))
        {
            // Local/dev: DefaultAzureCredential will fall back to developer credentials (Azure CLI / Visual Studio)
            credential = new DefaultAzureCredential();
        }
        else
        {
            // Production: use User Assigned Managed Identity by client id
            #pragma warning disable CS0618
            credential = new ManagedIdentityCredential(clientId);
            #pragma warning restore CS0618
        }

        services.AddSingleton<TokenCredential>(credential);
        services.AddHttpClient<LogicAppService>();
    })
    .ConfigureFunctionsWorkerDefaults()
    .Build();

await host.RunAsync();