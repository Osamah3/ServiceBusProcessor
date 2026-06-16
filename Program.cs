using Azure.Identity;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;
        var clientId = configuration["ManagedIdentityClientId"];

        var credential = new DefaultAzureCredential(
            new DefaultAzureCredentialOptions
            {
                ManagedIdentityClientId = clientId
            });

        services.AddSingleton(credential);
        services.AddHttpClient<LogicAppService>();
        services.AddSingleton<LogicAppService>();
    })
    .Build();

await host.RunAsync();