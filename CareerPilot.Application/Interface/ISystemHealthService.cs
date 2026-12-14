using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public interface ISystemHealthService
{
    Task<HealthResponseDto> CheckHealthAsync(
        string environmentName,
        CancellationToken cancellationToken = default);
}