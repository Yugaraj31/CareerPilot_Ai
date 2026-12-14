using CareerPilot.API.Controllers;
using CareerPilot.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace CareerPilot.Tests;

public class HealthControllerTests
{
    [Fact]
    public void Get_ReturnsOkWithHealthyStatus()
    {
        // Arrange
        var environment = new TestHostEnvironment { EnvironmentName = "Development" };
        var controller = new HealthController(environment);

        // Act
        var result = controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<HealthResponseDto>(okResult.Value);
        Assert.Equal("Healthy", payload.Status);
        Assert.Equal("CareerPilot.API", payload.Service);
        Assert.Equal("Development", payload.Environment);
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "CareerPilot.API";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}