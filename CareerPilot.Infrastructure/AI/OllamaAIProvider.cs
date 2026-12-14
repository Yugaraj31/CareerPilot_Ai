using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using CareerPilot.Application.Common.Options;
using CareerPilot.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CareerPilot.Infrastructure.AI;

public sealed class OllamaAIProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly AIOptions _options;
    private readonly ILogger<OllamaAIProvider> _logger;

    public OllamaAIProvider(
        HttpClient httpClient,
        IOptions<AIOptions> options,
        ILogger<OllamaAIProvider> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);

        var request = new OllamaGenerateRequest(
            Model: _options.OllamaModel,
            Prompt: prompt,
            Stream: false);

        try
        {
            using var response = await _httpClient.PostAsJsonAsync(
                "api/generate",
                request,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning(
                    "Ollama returned status {StatusCode}: {Body}",
                    response.StatusCode,
                    body);

                throw new InvalidOperationException(
                    $"Local AI service returned HTTP {(int)response.StatusCode}. Ensure model '{_options.OllamaModel}' is pulled.");
            }

            var payload = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

            if (payload is null || string.IsNullOrWhiteSpace(payload.Response))
            {
                throw new InvalidOperationException("Local AI service returned an empty response.");
            }

            return payload.Response.Trim();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Unable to reach Ollama at {BaseUrl}.", _options.OllamaBaseUrl);
            throw new InvalidOperationException(
                $"Local AI service is unavailable at {_options.OllamaBaseUrl}. Start Ollama and verify model '{_options.OllamaModel}'.",
                ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Ollama request timed out after {Timeout}s.", _options.TimeoutSeconds);
            throw new InvalidOperationException(
                $"Local AI request timed out after {_options.TimeoutSeconds} seconds.",
                ex);
        }
    }

    private sealed record OllamaGenerateRequest(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("prompt")] string Prompt,
        [property: JsonPropertyName("stream")] bool Stream);

    private sealed record OllamaGenerateResponse(
        [property: JsonPropertyName("response")] string? Response);
}