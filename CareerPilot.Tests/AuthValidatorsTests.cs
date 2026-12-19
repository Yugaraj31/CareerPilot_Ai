using CareerPilot.Application.DTOs;
using CareerPilot.Application.Validators;

namespace CareerPilot.Tests;

public class AuthValidatorsTests
{
    [Fact]
    public void RegisterValidator_Fails_WhenPasswordIsWeak()
    {
        var validator = new RegisterRequestValidator();
        var result = validator.Validate(new RegisterRequestDto("Test User", "test@example.com", "weak"));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void RegisterValidator_Passes_WhenPayloadIsValid()
    {
        var validator = new RegisterRequestValidator();
        var result = validator.Validate(new RegisterRequestDto("Test User", "test@example.com", "Strong@123"));

        Assert.True(result.IsValid);
    }
}