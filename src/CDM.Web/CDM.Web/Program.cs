using CDM.Web.Client.Pages;
using CDM.Web.Client.Services;
using CDM.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddBlazorBootstrap();


builder.Services.AddHttpClient("NewsAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["App:BaseUrl"] ?? "https://localhost:7124/");
    // Opcional: agregar headers comunes
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Para usar HttpClient por inyección de dependencia
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("NewsAPI"));

builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<IApiClientService, ApiClientService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(CDM.Web.Client._Imports).Assembly);

app.Run();
