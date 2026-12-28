using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CareerPilot.Tests;

public class CareerPilotApiIntegrationTests : IClassFixture<CareerPilotApiIntegrationTests.CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CareerPilotApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ProtectedEndpoint_Returns401_WithoutJwt()
    {
        var response = await _client.GetAsync("/api/Profile");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_Me_AdminCheck_And_JobMatch_EndToEndFlow()
    {
        // 1. Register candidate
        var email = $"candidate_{Guid.NewGuid():N}@example.com";
        var registerRes = await _client.PostAsJsonAsync("/api/Auth/register", new RegisterRequestDto(
            "Yugaraj Dev",
            email,
            "Strong@123"));

        Assert.Equal(HttpStatusCode.OK, registerRes.StatusCode);
        var auth = await registerRes.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(auth);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);

        // 2. Verify /api/Auth/me and RBAC on /api/Auth/admin-check
        var meRes = await _client.GetAsync("/api/Auth/me");
        Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);

        var adminRes = await _client.GetAsync("/api/Auth/admin-check");
        Assert.Equal(HttpStatusCode.Forbidden, adminRes.StatusCode);

        // 3. Create Job and compute Match Score
        var jobRes = await _client.PostAsJsonAsync("/api/Jobs", new CreateJobPostingRequestDto(
            "Contoso Tech",
            ".NET Full Stack Developer",
            "Looking for a .NET Full Stack Developer with 3+ years in C#, ASP.NET Core, MySQL, and React.",
            "Remote",
            "India",
            JobRemoteType.Remote,
            EmploymentType.FullTime,
            null,
            null));

        Assert.Equal(HttpStatusCode.Created, jobRes.StatusCode);
        var job = await jobRes.Content.ReadFromJsonAsync<JobDetailDto>();
        Assert.NotNull(job);

        var matchRes = await _client.PostAsJsonAsync($"/api/Jobs/{job!.Id}/match", new { });
        Assert.Equal(HttpStatusCode.OK, matchRes.StatusCode);
        var match = await matchRes.Content.ReadFromJsonAsync<JobMatchScoreDto>();
        Assert.NotNull(match);
        Assert.InRange(match!.OverallScore, 0, 100);
    }

    public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private const string TestSigningKey = "IntegrationTestSigningKeyWithAtLeast32Chars!";
        private readonly string _dbName = $"CareerPilotIntegration_{Guid.NewGuid():N}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=localhost;Database=test;User=test;Password=test;");
            builder.UseSetting("Jwt:SigningKey", TestSigningKey);
            builder.UseSetting("AI:Provider", "Disabled");

            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=test;User=test;Password=test;",
                    ["Jwt:SigningKey"] = TestSigningKey,
                    ["AI:Provider"] = "Disabled"
                });
            });

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<CareerPilotDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<CareerPilotDbContext>>();
                services.RemoveAll<CareerPilotDbContext>();
                services.RemoveAll<IAIProvider>();

                services.AddDbContext<CareerPilotDbContext>(options =>
                    options.UseInMemoryDatabase(_dbName)
                           .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

                services.AddScoped<IAIProvider, StubAIProvider>();
            });
        }
    }

    private sealed class StubAIProvider : IAIProvider
    {
        public Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default) =>
            Task.FromResult("""{"requiredExperienceYears":3.0,"requiredSkills":["C#","ASP.NET Core","MySQL","React"]}""");
    }
}