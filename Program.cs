using LeakyClient;
using Microsoft.Extensions.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceDiscovery();

builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.AddServiceDiscovery();
});

builder.Services.AddHttpClient("LeakyClient");

builder.Services.Configure<HttpClientFactoryOptions>("LeakyClient", options =>
{
    options.HandlerLifetime = TimeSpan.FromSeconds(10); // Leak happening more frequently for demo purposes
});

builder.Services.AddHostedService<HttpCallerService>();

var app = builder.Build();

app.Run();