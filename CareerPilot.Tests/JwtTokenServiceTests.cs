using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CareerPilot.Application.Common.Options;
using CareerPilot.Domain.Constants;
using CareerPilot.Infrastructure.Identity;
using Microsoft.Extensions.Options;

namespace CareerPilot.Tests;

public class JwtTokenServiceTests
{
    [Fact]
    public void GenerateAccessToken_IncludesExpectedClaims()
    {
        var service = new JwtTokenService(Options.Create(new JwtOptions
        {
            Issuer = "CareerPilot.API",
            Audience = "CareerPilot.Web",
            SigningKey = "ThisIsATestSigningKeyWithAtLeast32Characters!",
            AccessTokenMinutes = 15
        }));

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = "Yugaraj Dev",
            Email = "yugaraj@example.com"
        };

        var (token, expiresAtUtc) = service.GenerateAccessToken(user, [AppRoles.Candidate]);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.True(expiresAtUtc > DateTime.UtcNow);
        Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "yugaraj@example.com");
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == AppRoles.Candidate);
    }

    [Fact]
    public void ComputeTokenHash_IsDeterministic_AndDoesNotReturnRawToken()
    {
        var service = new JwtTokenService(Options.Create(new JwtOptions()));
        const string raw = "sample-refresh-token";

        var hash1 = service.ComputeTokenHash(raw);
        var hash2 = service.ComputeTokenHash(raw);

        Assert.Equal(hash1, hash2);
        Assert.NotEqual(raw, hash1);
        Assert.Equal(64, hash1.Length);
    }
}