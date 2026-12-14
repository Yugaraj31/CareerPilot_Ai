# CareerPilot AI

**Discover Jobs. Apply Smarter. Prepare Better. Get Interview Ready.**

An AI-powered job discovery, application tracking, and interview preparation platform built with **.NET 10**, **ASP.NET Core**, **MySQL**, **React + TypeScript**, and **Ollama (Qwen2.5 1.5B)**.

## Solution Structure

- `CareerPilot.Domain` — Core domain entities, enums, and value objects
- `CareerPilot.Application` — Use cases, services, DTOs, interfaces, and validators
- `CareerPilot.Infrastructure` — EF Core (MySQL), local/cloud AI providers, file storage, external integrations
- `CareerPilot.API` — ASP.NET Core Web API, controllers, middleware, OpenAPI/Swagger
- `CareerPilot.Workers` — Background services and scheduled jobs
- `CareerPilot.Tests` — Automated unit and integration tests
- `careerpilot-web` — React + TypeScript + Vite frontend (coming in Milestone 4)