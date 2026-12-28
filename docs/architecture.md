# System Architecture

CareerPilot AI follows a **Clean Architecture Modular Monolith**:
- **CareerPilot.Domain:** Dependency-free entities, enums, constants, and `BaseEntity`.
- **CareerPilot.Application:** Service interfaces, immutable `record` DTOs, FluentValidation validators, and custom exceptions.
- **CareerPilot.Infrastructure:** `CareerPilotDbContext` (EF Core 10 + `MySql.EntityFrameworkCore`), Identity/JWT services, `OllamaAIProvider` / `DisabledAIProvider`, `PdfPig`/`OpenXml`/`QuestPDF` document services, and business service implementations.
- **CareerPilot.API:** Thin controllers, native `.NET 10` OpenAPI + Swagger UI, `GlobalExceptionHandler` (`IExceptionHandler`), Serilog, CORS, and fixed-window rate limiting.
- **CareerPilot.Workers:** Periodic `BackgroundService` for public job board discovery sync.