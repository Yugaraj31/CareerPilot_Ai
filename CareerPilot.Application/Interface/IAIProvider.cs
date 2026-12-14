using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.Interfaces;

public interface IAIProvider
{
    Task<string> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}