using CDM.Application.Common.Interfaces;
using CDM.Domain.Common.Interfaces;
using CDM.Domain.Entities;
using CDM.Domain.Repositories;
using CDM.Infrastructure.Authentication;
using CDM.Infrastructure.Data;
using CDM.Infrastructure.Data.Initializers;
using CDM.Infrastructure.Data.Repositories;
using CDM.Infrastructure.HealthChecks;
using CDM.Infrastructure.Services;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CDM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Configuración de Mapster
        MapsterConfig.Configure();
        services.AddMapster();

        // 2. Configuración de Base de Datos
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlite(connectionString);
        }, ServiceLifetime.Scoped);

        services.AddDbContextFactory<ApplicationDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        }, ServiceLifetime.Scoped);

        // 3. Identity Core
        services.AddIdentity<User, Role>(options =>
        {
            // Configuración de Password
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 6;
            options.Password.RequiredUniqueChars = 1;

            // Opciones adicionales recomendadas
            options.SignIn.RequireConfirmedAccount = false;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
            options.Lockout.MaxFailedAccessAttempts = 5;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        services.AddHttpContextAccessor();
        services.AddScoped<IJwtConfigurationProvider, JwtConfigurationProvider>();
        services.AddScoped<IConfigurationService, ConfigurationService>();
        services.AddScoped<IUploadService, LocalFileUploadService>();
        services.AddScoped<IImageProcessingService, ImageProcessingService>();
        services.AddScoped<IImageService, ImageService>();


        //Repositorios
        services.AddScoped<IDynamicSorter, DynamicSorter>();
        services.AddScoped<IPaginator, Paginator>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ISettingRepository, SettingRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();

        // 10. Health Checks
        services.AddHealthChecks()
            .AddCheck<JwtConfigurationHealthCheck>("jwt-configuration");

        // 11. Servicios Inicializadores
        services.AddHostedService<UserInitializer>();
        services.AddHostedService<JwtBearerInitializer>();

        return services;
    }
}