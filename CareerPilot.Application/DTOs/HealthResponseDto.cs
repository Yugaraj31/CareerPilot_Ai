using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.DTOs;

public sealed record HealthResponseDto(
    string Status,
    string Service,
    string Environment,
    string DatabaseStatus,
    string AIProvider,
    string AIStatus,
    DateTime TimestampUtc
    );