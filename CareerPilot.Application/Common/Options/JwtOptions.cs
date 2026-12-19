using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.Common.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "CareerPilot.API";
    public string Audience { get; set; } = "CareerPilot.Web";
    public string SigningKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}