using CareerPilot.Application.Common.Options;
using CareerPilot.Application.Interfaces;
using CareerPilot.Infrastructure.AI;
using CareerPilot.Infrastructure.Identity;
using CareerPilot.Infrastructure.Persistence;
using CareerPilot.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CareerPilot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is missing. Set it via Visual Studio User Secrets.");
        }

        services.AddDbContext<CareerPilotDbContext>(options =>
            options.UseMySQL(connectionString));

        services.AddDataProtection();

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<CareerPilotDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));
        var aiOptions = configuration.GetSection(AIOptions.SectionName).Get<AIOptions>() ?? new AIOptions();
        var ollamaUri = new Uri(aiOptions.OllamaBaseUrl.TrimEnd('/') + "/");

        services.AddHttpClient<IAIProvider, OllamaAIProvider>(client =>
        {
            client.BaseAddress = ollamaUri;
            client.Timeout = TimeSpan.FromSeconds(aiOptions.TimeoutSeconds);
        });

        services.AddHttpClient("OllamaHealth", client =>
        {
            client.BaseAddress = ollamaUri;
            client.Timeout = TimeSpan.FromSeconds(3);
        });

        services.AddScoped<ISystemHealthService, SystemHealthService>();

        return services;
    }
}