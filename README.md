# CareerPilot AI

> **Discover Jobs. Apply Smarter. Prepare Better. Get Interview Ready.**

An end-to-end, full-stack **AI-powered job discovery, application management, and interview preparation platform** built with **.NET 10 LTS**, **ASP.NET Core Web API**, **Entity Framework Core**, **MySQL / TiDB**, **React + TypeScript**, and a pluggable **`IAIProvider`** architecture supporting both **local Ollama (`qwen2.5:1.5b`)** and **cloud Google Gemini (`gemini-2.5-flash`)**.

---

## Live Deployment

- **Live Web App (Netlify):** https://careerpilot-net-ai.netlify.app
- **Live API Health Endpoint (Render):** https://careerpilot-ai-7zkz.onrender.com/api/Health
- **GitHub Repository:** https://github.com/Yugaraj31/CareerPilot_Ai

> **Free-Tier Notice:** The backend runs on Render's Free Docker tier and spins down after 15 minutes of inactivity. If the app has been idle, the first request takes ~50–60 seconds to wake the container.

---

## Architecture Overview

CareerPilot AI is built as a **Clean Architecture Modular Monolith** rather than premature microservices, maintaining strict separation between domain logic, application contracts, infrastructure integrations, and presentation.

### Solution Structure (`CareerPilot_AI.slnx`)

```text
CareerPilot_AI/
├── CareerPilot.Domain/          # Core entities, enums, domain rules (CandidateProfile, JobPosting, Resume, StudyPlan, etc.)
├── CareerPilot.Application/     # DTOs, interfaces (IAIProvider, services), FluentValidation rules, options
├── CareerPilot.Infrastructure/  # EF Core MySQL DbContext, migrations, Identity + JWT, AI providers, business services
├── CareerPilot.API/             # ASP.NET Core Web API controllers, Serilog logging, OpenAPI/Swagger, CORS, rate limiting
├── CareerPilot.Workers/         # Background processing worker service
├── CareerPilot.Tests/           # Automated xUnit unit & integration tests
├── careerpilot-web/             # React + TypeScript + Vite + Material UI + Tailwind CSS frontend
├── docker/
│   └── Dockerfile.api           # Multi-stage .NET 10 production container for CareerPilot.API
└── .github/
    └── workflows/               # GitHub Actions CI pipeline (backend tests + frontend production build)
```

### Pluggable AI Strategy (`IAIProvider`)

All AI features depend strictly on `IAIProvider` rather than any hardcoded vendor SDK:

- **`OllamaAIProvider` (Local / Offline):** Runs CPU-friendly local inference using **`qwen2.5:1.5b`** (`http://localhost:11434`) on consumer hardware (8 GB RAM).
- **`GeminiAIProvider` (Cloud Production):** Connects to **Google Gemini (`gemini-2.5-flash`)** over HTTPS via Google AI Studio API key (`AI:Provider = "Gemini"`).
- **`DisabledAIProvider` + Deterministic Fallbacks:** When AI is disabled or unreachable, the platform degrades gracefully with rule-based extraction, deterministic compatibility scoring, baseline resume tailoring, and structured study templates.

---

## Core Modules & Engineering Highlights

1. **Authentication & Session Security**
   - ASP.NET Core Identity with JWT access tokens and rotated SHA-256 refresh tokens (`/api/Auth/register`, `/api/Auth/login`, `/api/Auth/refresh`, `/api/Auth/logout`, `/api/Auth/me`).
   - Supports login with **Username or Email** and rate-limited auth endpoints (`AuthPolicy`).
2. **Candidate Profile & Preferences**
   - Stores candidate title, years of experience, location, country preference, notice period, remote preference, GitHub/LinkedIn URLs, summary, skills, education, certifications, and work history.
3. **Resume Intelligence & Honest Tailoring**
   - Uploads PDF/DOCX resumes, extracts text safely, preserves original baselines as read-only versions, and creates tailored job-specific versions + cover letters.
   - **Strict Anti-Hallucination Rule:** Tailoring highlights verified matching keywords without inventing fake skills, titles, or qualifications.
   - Exports tailored versions to **PDF** and **DOCX** (with optional cover letter).
4. **Permitted Job Discovery & Morning Profile Picks**
   - Syncs public job feeds from **Greenhouse**, **Lever**, and **RSS** sources (`/api/Discovery/sources`, `/api/Discovery/sync/{sourceId}`) alongside manual JD entry.
   - Includes **Morning Picks** (`/api/Jobs/morning-picks`) ranked against the candidate's profile.
5. **Explainable Job Compatibility Scoring**
   - Extracts required/preferred skills, frameworks, databases, cloud needs, architecture requirements, and responsibilities.
   - Calculates a transparent **0–100 compatibility score** with matching, partially matching, and missing skill breakdowns.
6. **Application Tracker (Human-in-the-Loop)**
   - Tracks full application lifecycle statuses, portal details, notes, and explicit candidate approval requests before marking submissions as verified.
7. **Company Research**
   - Links company intelligence sources to active applications and synthesizes structured prep briefs.
8. **Interview Prep, Study Planner & AI Mock Interviews**
   - Generates role-specific interview Q&A, structured multi-day study plans with topics, flashcards, and coding exercises, and interactive AI-evaluated mock interview sessions.
9. **Readiness & Analytics Dashboard**
   - Visualizes overall interview readiness breakdown and weekly application/preparation activity using Recharts.
10. **System Diagnostics & Astra UI**
    - Live health dashboard (`/system-status`) reporting API, MySQL/TiDB connectivity, and active AI provider status plus interactive AI ping testing.
    - Responsive Astra Space Dark/Light theme across desktop and mobile.

---

## Tech Stack

| Layer | Technologies |
|---|---|
| **Backend** | C#, .NET 10 LTS, ASP.NET Core Web API, Entity Framework Core, ASP.NET Core Identity, JWT Bearer, FluentValidation, Serilog, OpenAPI / Swagger |
| **Frontend** | React, TypeScript, Vite, Material UI (MUI), Tailwind CSS, React Router, Axios, TanStack Query, Zustand, React Hook Form, Zod, Recharts |
| **Database** | MySQL 8.x (`MySql.EntityFrameworkCore`, `utf8mb4`) locally; **TiDB Cloud Starter** (MySQL-compatible, TLS) in cloud |
| **AI Providers** | Local **Ollama (`qwen2.5:1.5b`)**, Cloud **Google Gemini (`gemini-2.5-flash`)**, Deterministic Non-AI Fallbacks |
| **Cloud & DevOps** | Docker (`docker/Dockerfile.api`), GitHub Actions CI, **Render** (Backend Container), **Netlify** (Frontend SPA), **TiDB Cloud Starter** (DB) |

---

## Local Development Setup

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/)
- [MySQL 8.x Community Server](https://dev.mysql.com/downloads/mysql/)
- [Ollama](https://ollama.com/) (for local AI inference)

### 1. Pull the Local AI Model

```powershell
ollama pull qwen2.5:1.5b
ollama list
```

### 2. Configure Backend Secrets

```powershell
git clone https://github.com/Yugaraj31/CareerPilot_Ai.git
cd CareerPilot_Ai

dotnet user-secrets init --project CareerPilot.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=careerpilot_db;User=root;Password=YOUR_MYSQL_PASSWORD;CharSet=utf8mb4;" --project CareerPilot.API
dotnet user-secrets set "Jwt:SigningKey" "YOUR_RANDOM_SECRET_AT_LEAST_32_CHARS_LONG" --project CareerPilot.API
```

### 3. Apply Database Migrations & Run the API

```powershell
dotnet ef database update --project CareerPilot.Infrastructure --startup-project CareerPilot.API
dotnet run --project CareerPilot.API/CareerPilot.API.csproj --launch-profile http
```

- API runs at: `http://localhost:5080`
- Swagger / OpenAPI UI (Development): `http://localhost:5080/swagger`

### 4. Run the Frontend

In a separate terminal:

```powershell
cd careerpilot-web
npm install
npm run dev
```

- Frontend runs at: `http://localhost:5173` (defaults to `http://localhost:5080` when `VITE_API_BASE_URL` is unset).

### 5. Run Verification Checks

```powershell
# Backend build & tests
dotnet test

# Frontend TypeScript check & production bundle
cd careerpilot-web
npm run build
```

---

## Cloud Deployment Configuration

This project runs end-to-end on free cloud tiers without changing application code, purely via environment variables:

### Backend (Render Docker Web Service — `docker/Dockerfile.api`)

| Variable | Value |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | `Server=<TIDB_HOST>;Port=4000;Database=careerpilot_db;User=<PREFIX>.root;Password=<PASSWORD>;CharSet=utf8mb4;SslMode=Required;` |
| `Jwt__SigningKey` | 64+ character random secret |
| `Jwt__Issuer` | `CareerPilot.API` |
| `Jwt__Audience` | `CareerPilot.Web` |
| `AI__Provider` | `Gemini` |
| `AI__GeminiApiKey` | Google AI Studio API key |
| `AI__GeminiModel` | `gemini-2.5-flash` |
| `Cors__AllowedOrigins__0` | `https://careerpilot-net-ai.netlify.app` |

*(EF Core relational migrations execute automatically at startup before seeding Identity roles, and `PORT` is bound dynamically for cloud containers.)*

### Frontend (Netlify — Base directory: `careerpilot-web`)

- **Build command:** `npm run build`
- **Publish directory:** `dist`
- **SPA Routing:** `careerpilot-web/public/_redirects` (`/* /index.html 200`)
- **Environment Variable:** `VITE_API_BASE_URL=https://careerpilot-ai-7zkz.onrender.com`

---

## Key API Endpoints

| Area | Endpoints |
|---|---|
| **Auth** | `POST /api/Auth/register`, `POST /api/Auth/login`, `POST /api/Auth/refresh`, `POST /api/Auth/logout`, `GET /api/Auth/me` |
| **Profile & Resumes** | `GET/PUT /api/Profile`, `POST /api/Resumes/upload`, `POST /api/Resumes/{id}/tailor`, `GET /api/Resumes/{id}/versions/{versionId}/export/pdf` |
| **Jobs & Discovery** | `GET/POST /api/Jobs`, `GET /api/Jobs/morning-picks`, `POST /api/Jobs/{id}/match`, `POST /api/Discovery/sources`, `POST /api/Discovery/sync/{sourceId}` |
| **Applications & Research** | `GET/POST /api/Applications`, `PATCH /api/Applications/{id}/status`, `POST /api/companies/research-from-application/{applicationId}` |
| **Prep, Study & Mock** | `POST /api/interview-prep/generate`, `POST /api/study-plans/generate`, `POST /api/mock-interviews`, `POST /api/mock-interviews/{id}/answer` |
| **Dashboard & Health** | `GET /api/Dashboard/readiness`, `GET /api/Dashboard/analytics`, `GET /api/Health`, `POST /api/Health/ai-ping` |

---

## Screenshots

> Add your screenshots inside a `docs/screenshots/` folder and link them here (recommended: **Astra Dark Login**, **Readiness Dashboard**, **Jobs & Match**, and **System Status**).

---

## License

Built as an individual full-stack portfolio project by **Yugaraj** ([GitHub](https://github.com/Yugaraj31)).