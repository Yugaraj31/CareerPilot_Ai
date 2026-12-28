# CareerPilot AI

**Discover Jobs. Apply Smarter. Prepare Better. Get Interview Ready.**

CareerPilot AI is a full-stack career intelligence, job application tracking, and interview preparation platform built as a **Clean Architecture Modular Monolith** with **.NET 10**, **MySQL**, **React + TypeScript**, and **Local AI (Ollama / Qwen2.5 1.5B)**.

## Core Capabilities

- **Authentication & RBAC:** ASP.NET Core Identity, JWT Bearer tokens, SHA-256 hashed refresh-token rotation with reuse detection, rate limiting, and `Candidate` / `Administrator` roles.
- **Candidate Profile & Resume Intelligence:** PDF (`PdfPig`) and DOCX (`OpenXml`) upload with magic-byte validation, immutable original resume storage, AI + deterministic resume analysis, and job-specific tailoring with **QuestPDF** / **DOCX** export.
- **Job Discovery & Transparent Match Scoring:** Greenhouse, Lever, and XXE/SSRF-protected RSS feeds, duplicate/expiry detection, `BackgroundService` sync, and weighted compatibility scoring (35% Skills, 25% Experience, 15% Responsibilities, 10% Education, 10% Location, 5% Architecture).
- **Application Management & Company Research:** 14-stage application lifecycle with audit timeline (`ApplicationEvents`), explicit submission verification approvals, interview rounds, and source-attributed company intelligence.
- **Interview Prep, Study Planner, & Mock Interviews:** Role-filtered question bank (separating AI practice vs. community-reported sources), Quick/Standard/Deep study plans with flashcards & coding exercises, text-based 7-criteria mock interviews, Interview Readiness, and Recharts Analytics dashboards.

## Architecture

```mermaid
flowchart LR
    Web["React + TS + MUI + Vite"] -->|JWT + REST| API["CareerPilot.API (.NET 10)"]
    API --> App["CareerPilot.Application (DTOs, Validators, Interfaces)"]
    Infra["CareerPilot.Infrastructure"] --> App
    API --> Infra
    Workers["CareerPilot.Workers (BackgroundService)"] --> Infra
    Infra --> MySQL[("MySQL 8.x (utf8mb4)")]
    Infra --> Ollama["Ollama (qwen2.5:1.5b) / Fallback"]
```

## Local Setup

1. **Prerequisites:** .NET 10 SDK, Node.js 22+, MySQL 8.x, Ollama (`ollama pull qwen2.5:1.5b`).
2. **Database:** Create `careerpilot_db` (`utf8mb4`) and store `ConnectionStrings:DefaultConnection` + `Jwt:SigningKey` (32+ chars) in `CareerPilot.API` User Secrets (see `.env.example`).
3. **Migrate & Run Backend:**
   ```powershell
   dotnet ef database update --project CareerPilot.Infrastructure --startup-project CareerPilot.API
   dotnet run --project CareerPilot.API/CareerPilot.API.csproj --launch-profile http
   ```
4. **Run Frontend:**
   ```powershell
   cd careerpilot-web
   npm install
   npm run dev
   ```
5. **Run All Tests:**
   ```powershell
   dotnet test
   ```

## Documentation

- [Architecture](docs/architecture.md)
- [Database Design](docs/database-design.md)
- [AI Integration](docs/ai-integration.md)
- [Deployment Guide](docs/deployment-guide.md)
- [Security](docs/security.md)