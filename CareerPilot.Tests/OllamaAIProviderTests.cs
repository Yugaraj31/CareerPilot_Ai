using System.Net;
using System.Text;
using CareerPilot.Application.Common.Options;
using CareerPilot.Infrastructure.AI;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace CareerPilot.Tests;

public class OllamaAIProviderTests
{
    [Fact]
    public async Task GenerateAsync_ReturnsTrimmedResponse_WhenOllamaSucceeds()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.OK,
            """{"model":"qwen2.5:1.5b","response":"  CareerPilot AI ready.  ","done":true}""");

        using var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:11434/")
        };

        var provider = new OllamaAIProvider(
            client,
            Options.Create(new AIOptions()),
            NullLogger<OllamaAIProvider>.Instance);

        var result = await provider.GenerateAsync("Ping");

        Assert.Equal("CareerPilot AI ready.", result);
    }

    [Fact]
    public async Task GenerateAsync_ThrowsInvalidOperationException_WhenPromptIsWhitespace()
    {
        using var client = new HttpClient(new StubHttpMessageHandler(HttpStatusCode.OK, "{}"))
        {
            BaseAddress = new Uri("http://localhost:11434/")
        };

        var provider = new OllamaAIProvider(
            client,
            Options.Create(new AIOptions()),
            NullLogger<OllamaAIProvider>.Instance);

        await Assert.ThrowsAsync<ArgumentException>(() => provider.GenerateAsync("   "));
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string _jsonBody;

        public StubHttpMessageHandler(HttpStatusCode statusCode, string jsonBody)
        {
            _statusCode = statusCode;
            _jsonBody = jsonBody;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_jsonBody, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }
}