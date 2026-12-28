using CareerPilot.Application.Interfaces;

namespace CareerPilot.Infrastructure.AI;

public sealed class DisabledAIProvider : IAIProvider
{
    public Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException(
            "AI inference is disabled in this environment. Deterministic fallback analysis remains active.");
    }
}