using CareerPilot.API.Controllers;
using CareerPilot.Application.Common.Options;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CareerPilot.Tests;

public class HealthControllerTests
{
    [Fact]
    public async Task Get_ReturnsOkWithHealthyStatus()
    {
        var environment = new TestHostEnvironment { EnvironmentName = "Development" };
        var healthService = new FakeHealthService();
        var aiProvider = new FakeAIProvider();
        var options = Options.Create(new AIOptions());
        var controller = new HealthController(environment, healthService, aiProvider, options);

        var result = await controller.Get(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<HealthResponseDto>(okResult.Value);
        Assert.Equal("Healthy", payload.Status);
        Assert.Equal("Connected", payload.DatabaseStatus);
        Assert.Equal("Available", payload.AIStatus);
    }

    [Fact]
    public async Task PingAI_ReturnsOk_WhenProviderResponds()
    {
        var environment = new TestHostEnvironment();
        var controller = new HealthController(
            environment,
            new FakeHealthService(),
            new FakeAIProvider(),
            Options.Create(new AIOptions()));

        var result = await controller.PingAI(
            new AIPingRequestDto("Say hello"),
            CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AIPingResponseDto>(okResult.Value);
        Assert.Equal("Ollama", payload.Provider);
        Assert.Equal("Mock AI response", payload.Response);
    }

    private sealed class FakeHealthService : ISystemHealthService
    {
        public Task<HealthResponseDto> CheckHealthAsync(
            string environmentName,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new HealthResponseDto(
                "Healthy",
                "CareerPilot.API",
                environmentName,
                "Connected",
                "Ollama (qwen2.5:1.5b)",
                "Available",
                DateTime.UtcNow));
    }

    private sealed class FakeAIProvider : IAIProvider
    {
        public Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default) =>
            Task.FromResult("Mock AI response");
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "CareerPilot.API";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}