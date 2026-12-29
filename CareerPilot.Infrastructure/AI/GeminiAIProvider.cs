using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using CareerPilot.Application.Common.Options;
using CareerPilot.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CareerPilot.Infrastructure.AI;

public sealed class GeminiAIProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly AIOptions _options;
    private readonly ILogger<GeminiAIProvider> _logger;

    public GeminiAIProvider(
        HttpClient httpClient,
        IOptions<AIOptions> options,
        ILogger<GeminiAIProvider> logger)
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

        if (string.IsNullOrWhiteSpace(_options.GeminiApiKey))
        {
            throw new InvalidOperationException(
                "AI:GeminiApiKey is missing. Set it via configuration or environment variable AI__GeminiApiKey.");
        }

        var model = string.IsNullOrWhiteSpace(_options.GeminiModel)
            ? "gemini-2.5-flash"
            : _options.GeminiModel.Trim();

        var payload = new GeminiRequest(
            Contents: [new GeminiContent([new GeminiPart(prompt)])],
            GenerationConfig: new GeminiGenerationConfig(Temperature: 0.3));

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"v1beta/models/{model}:generateContent");
        httpRequest.Headers.Add("x-goog-api-key", _options.GeminiApiKey.Trim());
        httpRequest.Content = JsonContent.Create(payload);

        try
        {
            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning(
                    "Gemini returned status {StatusCode}: {Body}",
                    response.StatusCode,
                    body);

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    throw new InvalidOperationException(
                        "Gemini free-tier rate limit reached. Please wait a moment and try again.");
                }

                throw new InvalidOperationException(
                    $"Gemini AI service returned HTTP {(int)response.StatusCode}.");
            }

            var result = await response.Content.ReadFromJsonAsync<GeminiResponse>(
                cancellationToken: cancellationToken);

            var text = result?.Candidates?
                .FirstOrDefault()?
                .Content?
                .Parts?
                .Select(p => p.Text)
                .FirstOrDefault(t => !string.IsNullOrWhiteSpace(t));

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new InvalidOperationException("Gemini AI service returned an empty response.");
            }

            return text.Trim();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Unable to reach Gemini API.");
            throw new InvalidOperationException("Cloud AI service (Gemini) is unreachable.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Gemini request timed out after {Timeout}s.", _options.TimeoutSeconds);
            throw new InvalidOperationException(
                $"Cloud AI request timed out after {_options.TimeoutSeconds} seconds.",
                ex);
        }
    }

    private sealed record GeminiRequest(
        [property: JsonPropertyName("contents")] GeminiContent[] Contents,
        [property: JsonPropertyName("generationConfig")] GeminiGenerationConfig GenerationConfig);

    private sealed record GeminiContent(
        [property: JsonPropertyName("parts")] GeminiPart[] Parts);

    private sealed record GeminiPart(
        [property: JsonPropertyName("text")] string? Text);

    private sealed record GeminiGenerationConfig(
        [property: JsonPropertyName("temperature")] double Temperature);

    private sealed record GeminiResponse(
        [property: JsonPropertyName("candidates")] GeminiCandidate[]? Candidates);

    private sealed record GeminiCandidate(
        [property: JsonPropertyName("content")] GeminiContent? Content);
}