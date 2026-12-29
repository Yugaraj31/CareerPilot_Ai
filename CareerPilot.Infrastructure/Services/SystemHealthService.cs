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
        var aiStatus = await CheckAIAsync(cancellationToken);
        var overallStatus = dbStatus == "Connected" ? "Healthy" : "Degraded";

        var modelName = string.Equals(_aiOptions.Provider, "Gemini", StringComparison.OrdinalIgnoreCase)
            ? _aiOptions.GeminiModel
            : _aiOptions.OllamaModel;

        return new HealthResponseDto(
            Status: overallStatus,
            Service: "CareerPilot.API",
            Environment: environmentName,
            DatabaseStatus: dbStatus,
            AIProvider: $"{_aiOptions.Provider} ({modelName})",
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

    private async Task<string> CheckAIAsync(CancellationToken cancellationToken)
    {
        if (string.Equals(_aiOptions.Provider, "Disabled", StringComparison.OrdinalIgnoreCase))
        {
            return "Unavailable";
        }

        if (string.Equals(_aiOptions.Provider, "Gemini", StringComparison.OrdinalIgnoreCase))
        {
            return string.IsNullOrWhiteSpace(_aiOptions.GeminiApiKey) ? "Unavailable" : "Available";
        }

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(5));

            var baseUrl = string.IsNullOrWhiteSpace(_aiOptions.OllamaBaseUrl)
                ? "http://127.0.0.1:11434"
                : _aiOptions.OllamaBaseUrl.TrimEnd('/');

            var client = _httpClientFactory.CreateClient("OllamaHealth");
            using var response = await client.GetAsync($"{baseUrl}/api/tags", timeoutCts.Token);
            return response.IsSuccessStatusCode ? "Available" : "Unavailable";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ollama health check failed for {OllamaBaseUrl}.", _aiOptions.OllamaBaseUrl);
            return "Unavailable";
        }
    }
}