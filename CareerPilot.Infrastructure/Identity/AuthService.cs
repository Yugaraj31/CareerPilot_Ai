using CareerPilot.Application.Common.Exceptions;
using CareerPilot.Application.Common.Options;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Constants;
using CareerPilot.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CareerPilot.Infrastructure.Identity;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly CareerPilotDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        CareerPilotDbContext dbContext,
        IJwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions,
        IServiceProvider serviceProvider,
        IHostEnvironment environment,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
        _serviceProvider = serviceProvider;
        _environment = environment;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(
    RegisterRequestDto request,
    string? ipAddress,
    CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);

        var normalizedEmail = request.Email.Trim();
        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            throw new ConflictException("An account with this email address already exists.");
        }

        var userName = string.IsNullOrWhiteSpace(request.UserName) ? normalizedEmail : request.UserName.Trim();
        if (await _userManager.FindByNameAsync(userName) is not null)
        {
            throw new ConflictException("This username is already taken.");
        }

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = normalizedEmail,
            FullName = request.FullName.Trim(),
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw MapIdentityErrors(createResult);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, AppRoles.Candidate);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            throw MapIdentityErrors(roleResult);
        }

        return await IssueAuthResponseAsync(user, [AppRoles.Candidate], ipAddress, cancellationToken);
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginRequestDto request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);

        var identifier = request.UsernameOrEmail.Trim();
        var user = identifier.Contains('@')
            ? await _userManager.FindByEmailAsync(identifier)
            : await _userManager.FindByNameAsync(identifier);

        user ??= await _userManager.FindByEmailAsync(identifier);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid username/email or password.");
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            throw new UnauthorizedAccessException("Account is temporarily locked due to failed login attempts.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
        {
            await _userManager.AccessFailedAsync(user);
            throw new UnauthorizedAccessException("Invalid username/email or password.");
        }

        await _userManager.ResetAccessFailedCountAsync(user);
        var roles = (await _userManager.GetRolesAsync(user)).ToList();

        return await IssueAuthResponseAsync(user, roles, ipAddress, cancellationToken);
    }

    public async Task<AuthResponseDto> RefreshAsync(
        RefreshTokenRequestDto request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);

        var tokenHash = _jwtTokenService.ComputeTokenHash(request.RefreshToken);
        var storedToken = await _dbContext.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        if (storedToken.IsRevoked)
        {
            _logger.LogWarning("Revoked refresh token reuse detected for UserId {UserId}.", storedToken.UserId);
            await RevokeAllActiveTokensAsync(storedToken.UserId, cancellationToken);
            throw new UnauthorizedAccessException("Refresh token has already been revoked.");
        }

        if (storedToken.IsExpired || !storedToken.User.IsActive)
        {
            throw new UnauthorizedAccessException("Refresh token has expired or account is inactive.");
        }

        var rawNewRefresh = _jwtTokenService.GenerateRefreshToken();
        var newHash = _jwtTokenService.ComputeTokenHash(rawNewRefresh);
        var newExpiry = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        storedToken.RevokedAtUtc = DateTime.UtcNow;
        storedToken.ReplacedByTokenHash = newHash;

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = storedToken.UserId,
            TokenHash = newHash,
            ExpiresAtUtc = newExpiry,
            CreatedByIp = ipAddress
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var roles = (await _userManager.GetRolesAsync(storedToken.User)).ToList();
        var (accessToken, accessExpiresAt) = _jwtTokenService.GenerateAccessToken(storedToken.User, roles);

        return new AuthResponseDto(
            AccessToken: accessToken,
            AccessTokenExpiresAtUtc: accessExpiresAt,
            RefreshToken: rawNewRefresh,
            RefreshTokenExpiresAtUtc: newExpiry,
            User: new UserProfileSummaryDto(storedToken.User.Id, storedToken.User.FullName, storedToken.User.Email ?? string.Empty, roles));
    }

    public async Task LogoutAsync(LogoutRequestDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return;
        }

        var tokenHash = _jwtTokenService.ComputeTokenHash(request.RefreshToken);
        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        if (storedToken is not null && !storedToken.IsRevoked)
        {
            storedToken.RevokedAtUtc = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<ForgotPasswordResponseDto> ForgotPasswordAsync(
        ForgotPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is not null && user.IsActive)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            if (_environment.IsDevelopment())
            {
                _logger.LogInformation(
                    "[DEV ONLY] Password reset token generated for {Email}: {ResetToken}",
                    user.Email,
                    token);
            }
        }

        return new ForgotPasswordResponseDto(
            "If an account with that email exists, password reset instructions have been generated.");
    }

    public async Task ResetPasswordAsync(
        ResetPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.IsActive)
        {
            throw new ArgumentException("Invalid password reset request.");
        }

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            throw MapIdentityErrors(result);
        }

        await RevokeAllActiveTokensAsync(user.Id, cancellationToken);
    }

    public async Task<UserProfileSummaryDto> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
        {
            throw new KeyNotFoundException("User account was not found.");
        }

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        return new UserProfileSummaryDto(user.Id, user.FullName, user.Email ?? string.Empty, roles);
    }

    private async Task<AuthResponseDto> IssueAuthResponseAsync(
        ApplicationUser user,
        IReadOnlyList<string> roles,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var (accessToken, accessExpiresAt) = _jwtTokenService.GenerateAccessToken(user, roles);
        var rawRefreshToken = _jwtTokenService.GenerateRefreshToken();
        var refreshExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = _jwtTokenService.ComputeTokenHash(rawRefreshToken),
            ExpiresAtUtc = refreshExpiresAt,
            CreatedByIp = ipAddress
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto(
            AccessToken: accessToken,
            AccessTokenExpiresAtUtc: accessExpiresAt,
            RefreshToken: rawRefreshToken,
            RefreshTokenExpiresAtUtc: refreshExpiresAt,
            User: new UserProfileSummaryDto(user.Id, user.FullName, user.Email ?? string.Empty, roles));
    }

    private async Task RevokeAllActiveTokensAsync(Guid userId, CancellationToken cancellationToken)
    {
        var activeTokens = await _dbContext.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = DateTime.UtcNow;
        }

        if (activeTokens.Count > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task ValidateAsync<T>(T instance, CancellationToken cancellationToken)
    {
        var validator = _serviceProvider.GetService<IValidator<T>>();
        if (validator is null)
        {
            return;
        }

        var result = await validator.ValidateAsync(instance, cancellationToken);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            throw new AppValidationException(errors);
        }
    }

    private static AppValidationException MapIdentityErrors(IdentityResult result)
    {
        var errors = result.Errors
            .GroupBy(e => e.Code)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

        return new AppValidationException(errors);
    }
}