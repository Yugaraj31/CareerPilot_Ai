using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.Common.Options;

public sealed class AIOptions
{
    public const string SectionName = "AI";

    public string Provider { get; set; } = "Ollama";
    public string OllamaBaseUrl { get; set; } = "http://localhost:11434";
    public string OllamaModel { get; set; } = "qwen2.5:1.5b";
    public string GeminiApiKey { get; set; } = string.Empty;
    public string GeminiModel { get; set; } = "gemini-2.5-flash";
    public int TimeoutSeconds { get; set; } = 60;
}