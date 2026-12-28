# AI Integration Strategy

- **Abstraction:** All AI features depend only on `IAIProvider.GenerateAsync(string prompt, CancellationToken)`.
- **Local Development:** Uses `OllamaAIProvider` (`http://localhost:11434`) running `qwen2.5:1.5b` CPU-first with truncated prompt payloads for 8 GB RAM hardware.
- **Hosted / Fallback Mode:** Uses `DisabledAIProvider` (or an optional hosted provider) when local Ollama is unavailable; every AI workflow includes a deterministic C# fallback so core features never fail.
- **Integrity & Prompt Defense:** Untrusted resume/job/source text is wrapped in `<...>` data delimiters with explicit instructions forbidding fabricated skills, experience, or historical interview claims.