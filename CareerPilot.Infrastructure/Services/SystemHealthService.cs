using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Application.Common.Options;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CareerPilot.Infrastructure.Services;

public sealed class SystemHealthService : ISystemHealthService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly AIOptions _aiOptions;
    private readonly ILogger<SystemHealthService> _logger;

    public SystemHealthService(
        CareerPilotDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        IOptions<AIOptions> aiOptions,
        ILogger<SystemHealthService> logger)
    {
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _aiOptions = aiOptions.Value;
        _logger = logger;
    }

    public async Task<HealthResponseDto> CheckHealthAsync(
        string environmentName,
        CancellationToken cancellationToken = default)
    {
        var dbStatus = await CheckDatabaseAsync(cancellationToken);
        var aiStatus = await CheckOllamaAsync(cancellationToken);

        var overallStatus = dbStatus == "Connected" ? "Healthy" : "Degraded";

        return new HealthResponseDto(
            Status: overallStatus,
            Service: "CareerPilot.API",
            Environment: environmentName,
            DatabaseStatus: dbStatus,
            AIProvider: $"{_aiOptions.Provider} ({_aiOptions.OllamaModel})",
            AIStatus: aiStatus,
            TimestampUtc: DateTime.UtcNow);
    }

    private async Task<string> CheckDatabaseAsync(CancellationToken cancellationToken)
    {
        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            return canConnect ? "Connected" : "Disconnected";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Database health check failed.");
            return "Disconnected";
        }
    }

    private async Task<string> CheckOllamaAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(3));

            var client = _httpClientFactory.CreateClient("OllamaHealth");
            using var response = await client.GetAsync("api/tags", timeoutCts.Token);
            return response.IsSuccessStatusCode ? "Available" : "Unavailable";
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Ollama health check failed.");
            return "Unavailable";
        }
    }
}