using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Application.Common.Options;
using CareerPilot.Application.Interfaces;
using CareerPilot.Infrastructure.AI;
using CareerPilot.Infrastructure.Persistence;
using CareerPilot.Infrastructure.Services;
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