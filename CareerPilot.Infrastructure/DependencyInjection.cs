using System.Text;
using CareerPilot.Application.Common.Options;
using CareerPilot.Application.Interfaces;
using CareerPilot.Infrastructure.AI;
using CareerPilot.Infrastructure.FileStorage;
using CareerPilot.Infrastructure.Identity;
using CareerPilot.Infrastructure.Persistence;
using CareerPilot.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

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
                "ConnectionStrings:DefaultConnection is missing. Set it via Visual Studio User Secrets or environment variables.");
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

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey) || jwtOptions.SigningKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:SigningKey is missing or shorter than 32 characters. Set it via Visual Studio User Secrets or environment variables.");
        }

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtSettings) =>
            {
                var jwt = jwtSettings.Value;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));
        var aiOptions = configuration.GetSection(AIOptions.SectionName).Get<AIOptions>() ?? new AIOptions();
        var ollamaUri = new Uri(aiOptions.OllamaBaseUrl.TrimEnd('/') + "/");

        if (string.Equals(aiOptions.Provider, "Disabled", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IAIProvider, DisabledAIProvider>();
        }
        else if (string.Equals(aiOptions.Provider, "Gemini", StringComparison.OrdinalIgnoreCase))
        {
            services.AddHttpClient<IAIProvider, GeminiAIProvider>(client =>
            {
                client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
                client.Timeout = TimeSpan.FromSeconds(aiOptions.TimeoutSeconds);
            });
        }
        else
        {
            services.AddHttpClient<IAIProvider, OllamaAIProvider>(client =>
            {
                client.BaseAddress = ollamaUri;
                client.Timeout = TimeSpan.FromSeconds(aiOptions.TimeoutSeconds);
            });
        }

        services.AddScoped<ISystemHealthService, SystemHealthService>();
        services.AddScoped<ICandidateProfileService, CandidateProfileService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IDocumentTextExtractor, DocumentTextExtractor>();
        services.AddScoped<IResumeService, ResumeService>();
        services.AddScoped<JobRequirementExtractor>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IDocumentExportService, DocumentExportService>();
        services.AddScoped<IResumeTailoringService, ResumeTailoringService>();
        services.AddScoped<IApplicationService, ApplicationService>();
        services.AddHttpClient("JobDiscovery", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(20);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("CareerPilotAI-JobDiscovery/1.0");
        });
        services.AddScoped<IJobDiscoveryService, JobDiscoveryService>();
        services.AddScoped<ICompanyResearchService, CompanyResearchService>();
        services.AddScoped<IInterviewPrepService, InterviewPrepService>();
        services.AddScoped<IStudyPlannerService, StudyPlannerService>();
        services.AddScoped<MockInterviewEvaluator>();
        services.AddScoped<IMockInterviewService, MockInterviewService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}