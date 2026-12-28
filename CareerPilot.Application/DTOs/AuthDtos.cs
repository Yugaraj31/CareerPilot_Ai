using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.DTOs;

public sealed record RegisterRequestDto(
    string FullName,
    string Email,
    string Password,
    string? UserName = null);

public sealed record LoginRequestDto(
    string UsernameOrEmail,
    string Password);

public sealed record RefreshTokenRequestDto(
    string RefreshToken);

public sealed record LogoutRequestDto(
    string RefreshToken);

public sealed record ForgotPasswordRequestDto(
    string Email);

public sealed record ResetPasswordRequestDto(
    string Email,
    string Token,
    string NewPassword);

public sealed record UserProfileSummaryDto(
    Guid UserId,
    string FullName,
    string Email,
    IReadOnlyList<string> Roles);

public sealed record AuthResponseDto(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc,
    UserProfileSummaryDto User);

public sealed record ForgotPasswordResponseDto(
    string Message);