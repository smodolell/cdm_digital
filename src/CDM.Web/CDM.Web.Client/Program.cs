using CDM.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);


var a = builder.Configuration["App:BaseUrl"];

builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["App:BaseUrl"] ?? "https://localhost:7071/")
    });

builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<IApiClientService, ApiClientService>();

builder.Services.AddBlazorBootstrap();

await builder.Build().RunAsync();
