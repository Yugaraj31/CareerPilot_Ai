using CareerPilot.Application.Interfaces;

namespace CareerPilot.Workers;

public class Worker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<Worker> _logger;

    public Worker(IServiceScopeFactory scopeFactory, ILogger<Worker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var discoveryService = scope.ServiceProvider.GetRequiredService<IJobDiscoveryService>();
                var results = await discoveryService.SyncAllActiveSourcesAsync(stoppingToken);
                _logger.LogInformation("Job discovery background sync finished for {Count} sources.", results.Count);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error occurred during periodic job discovery sync.");
            }

            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }
    }
}