# Security Controls

- Password hashing via ASP.NET Core Identity with 5-attempt lockout.
- Short-lived HS256 JWT access tokens (`15m`) + SHA-256 hashed refresh-token rotation with reuse detection.
- Strict per-user ownership checks on all Profile, Resume, Job, Application, Study Plan, and Mock Interview endpoints.
- Resume uploads restricted to `.pdf`/`.docx` (max 5 MB) with magic-byte validation and UUID storage outside Git.
- External RSS/URL discovery blocks `localhost`, private/link-local IPs (SSRF), and XML DTDs (XXE).
- Fixed-window rate limiting on `/api/Auth/*` and centralized `ProblemDetails` error handling without leaking production stack traces.