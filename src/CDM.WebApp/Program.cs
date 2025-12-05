using BitzArt.Blazor.Auth.Server;
using BitzArt.Blazor.Cookies;
using Microsoft.Extensions.FileProviders;
using CDM.Application;
using CDM.Infrastructure;
using CDM.Infrastructure.Services;
using CDM.WebApp;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;


builder.AddBlazorCookies();
builder.AddBlazorAuth();
builder.Services.AddScoped<JwtService>();


builder.AddBlazorCookies();
builder.AddBlazorAuth<CustomAuthenticationService>();
builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration)
    .AddWebApp(builder.Configuration);
var app = builder.Build();

app.UseWebApp(builder.Configuration, builder.Environment);


app.MapAuthEndpoints();

app.Run();

