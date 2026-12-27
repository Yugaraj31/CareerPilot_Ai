using CareerPilot.Domain.Enums;

namespace CareerPilot.Infrastructure.Services;

public sealed record QuestionTemplate(
    string Topic,
    string[] MatchKeywords,
    QuestionCategory Category,
    QuestionDifficulty Difficulty,
    string QuestionText,
    string ExpectedAnswer,
    string Explanation,
    string? Example,
    string[] FollowUpQuestions);

public static class InterviewQuestionFallbackBank
{
    private static readonly QuestionTemplate[] Templates =
    [
        new("C# & OOP", ["C#", ".NET", "OOP"], QuestionCategory.Technical, QuestionDifficulty.Intermediate,
            "Explain SOLID principles in C# and give a concrete example of Dependency Inversion in an ASP.NET Core service.",
            "Dependency Inversion states high-level modules should not depend on low-level modules; both should depend on abstractions (e.g., IAIProvider injected via DI rather than instantiating OllamaAIProvider directly).",
            "Decoupling business workflows from concrete HTTP/DB implementations enables unit testing with fakes and provider swapping without rewriting services.",
            "public class ResumeService(IAIProvider aiProvider) { ... }",
            ["How do you avoid violating Interface Segregation when a service grows?", "When is an abstract class preferable to an interface?"]),

        new("ASP.NET Core & Middleware", ["ASP.NET Core", "Web API", ".NET"], QuestionCategory.Debugging, QuestionDifficulty.Intermediate,
            "Your React app gets a CORS error even though AddCors() and UseCors() are present in Program.cs, and authenticated endpoints return 401 unexpectedly. What middleware ordering issues cause this?",
            "UseCors must run before UseAuthentication, UseAuthorization, and MapControllers; UseAuthentication must always precede UseAuthorization.",
            "Middleware executes sequentially on requests. Placing MapControllers or UseAuthorization before UseCors blocks preflight OPTIONS requests.",
            "app.UseExceptionHandler(); app.UseCors(\"FrontendPolicy\"); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();",
            ["How does IExceptionHandler in .NET 10 differ from custom Try/Catch middleware?"]),

        new("Dependency Injection", ["ASP.NET Core", ".NET", "Dependency Injection"], QuestionCategory.Technical, QuestionDifficulty.Intermediate,
            "What is a captive dependency in ASP.NET Core DI and what happens if a Singleton service injects a Scoped DbContext?",
            "A captive dependency occurs when a longer-lived service holds a shorter-lived dependency. Injecting a Scoped DbContext into a Singleton throws an InvalidOperationException at startup in Development (scope validation) or causes concurrency bugs/stale connections.",
            "Use IServiceScopeFactory inside Singleton/BackgroundService classes to create a fresh scope per unit of work.",
            "using var scope = _scopeFactory.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<CareerPilotDbContext>();",
            ["When should you use AddHttpClient vs Singleton HttpClient?"]),

        new("Entity Framework Core & LINQ", ["Entity Framework", "EF Core", "LINQ"], QuestionCategory.Technical, QuestionDifficulty.Intermediate,
            "How do you prevent N+1 query issues in EF Core and optimize read-only list endpoints?",
            "Use eager loading (.Include/.ThenInclude) or explicit .Select() projections, and add .AsNoTracking() on read-only queries so EF Core skips change-tracker snapshots.",
            "Lazy/looped queries fire one SQL round trip per parent row; projections fetch only required columns in a single SQL query.",
            "await _db.JobPostings.AsNoTracking().Include(j => j.Company).Select(...).ToListAsync();",
            ["What is the trade-off of AsSplitQuery() with multiple collection Includes?"]),

        new("JWT & Authentication", ["JWT", "Authentication", "ASP.NET Core"], QuestionCategory.Architecture, QuestionDifficulty.Intermediate,
            "How do you implement secure refresh token rotation and handle stolen refresh token reuse in a Web API?",
            "Store only SHA-256 hashes of refresh tokens in the database, mark the old token revoked and replaced on each /refresh call inside a transaction, and revoke all active tokens for the user if an already-revoked token is replayed.",
            "Hashing protects tokens even if DB backups leak; reuse detection limits exposure window if a token is stolen.",
            "var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));",
            ["Why keep AccessToken lifetimes short (15 min) while RefreshTokens live longer?"]),

        new("SQL & MySQL", ["SQL", "MySQL", "SQL Server", "PostgreSQL", "Oracle"], QuestionCategory.Sql, QuestionDifficulty.Intermediate,
            "Given JobApplications(Id, CandidateProfileId, Status, AppliedAtUtc), write a SQL query to count applications per status and explain what index improves filtering by CandidateProfileId + Status.",
            "Use GROUP BY Status and add a composite index on (CandidateProfileId, Status) matching the equality predicates in the WHERE clause.",
            "Leading with the high-cardinality tenant/user column (CandidateProfileId) narrows the B-Tree scan before grouping or filtering by Status.",
            "SELECT Status, COUNT(*) AS Total FROM JobApplications WHERE CandidateProfileId = @id GROUP BY Status;",
            ["How does utf8mb4 affect composite index key length limits in MySQL?"]),

        new("React & TypeScript", ["React", "TypeScript", "JavaScript"], QuestionCategory.Technical, QuestionDifficulty.Intermediate,
            "Why use TanStack Query alongside Axios instead of manual useEffect + useState fetching in React?",
            "TanStack Query manages caching, request deduplication, stale-while-revalidate background updates, loading/error states, and mutation invalidation automatically.",
            "Manual useEffect fetching often introduces race conditions, missing cleanup/abort signals, and duplicated loading state boilerplate.",
            "const { data, isLoading, isError } = useQuery({ queryKey: ['jobs'], queryFn: jobsApi.list });",
            ["How do you handle race conditions if you must cancel an Axios request on unmount?"]),

        new("Angular", ["Angular", "TypeScript"], QuestionCategory.Technical, QuestionDifficulty.Intermediate,
            "How do Angular RxJS switchMap and mergeMap differ when handling live search inputs vs parallel save actions?",
            "switchMap cancels the previous inner Observable when a new value emits (ideal for search-as-you-type), whereas mergeMap runs all inner Observables concurrently.",
            "Using switchMap with debounceTime prevents stale search responses from overwriting newer results.",
            "searchControl.valueChanges.pipe(debounceTime(300), switchMap(q => this.api.search(q)))",
            ["When would you choose exhaustMap (e.g., login form submission)?"]),

        new("Coding & DSA", ["C#", "Java", "TypeScript", "Data Structures"], QuestionCategory.Coding, QuestionDifficulty.Intermediate,
            "Write a method in your primary language to detect duplicate job postings in O(n) time while preserving insertion order.",
            "Normalize the deduplication key (e.g., lowercase company + title), track seen keys in a HashSet<string>, and collect unique items in a List.",
            "HashSet lookup is O(1) average time, giving O(n) overall time and O(n) space.",
            "var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase); foreach (var j in jobs) if (seen.Add(key)) result.Add(j);",
            ["What happens to memory if you stream 10 million job postings instead of loading them into a List?"]),

        new("Docker & Cloud", ["Docker", "Azure", "AWS", "Cloud"], QuestionCategory.ScenarioBased, QuestionDifficulty.Intermediate,
            "Why must a Dockerized ASP.NET Core API never point to http://localhost:11434 when trying to reach another container or a developer's host machine?",
            "Inside a container, localhost refers to the container's own network namespace, not the host PC or sibling containers.",
            "Use configuration-driven base URLs (environment variables) such as service names on a Docker network or hosted inference endpoints with authentication.",
            "AI__OllamaBaseUrl=http://host.docker.internal:11434",
            ["How do you pass database secrets safely to containers without baking them into the Dockerfile?"]),

        new("System Design", ["System Design", "Microservices", "REST API", "Clean Architecture"], QuestionCategory.SystemDesign, QuestionDifficulty.Advanced,
            "Design a job discovery and compatibility-scoring system that ingests external job boards periodically without blocking user API requests.",
            "Separate user-facing REST APIs from a BackgroundService worker; persist raw postings deduplicated via ContentHash, run lightweight keyword/requirement extraction asynchronously, and compute match scores with indexed queries and pagination.",
            "Decoupling external HTTP polling from interactive requests keeps API latency predictable and enforces rate-limit politeness.",
            "API -> MySQL <- BackgroundService (6h sync + polite delays + idempotent upsert)",
            ["When would you split a Modular Monolith worker into an independent queue/worker process?"]),

        new("Behavioral & STAR", ["Behavioral", "HR", "STAR"], QuestionCategory.StarFormat, QuestionDifficulty.Basic,
            "Tell me about a challenging production bug you debugged end-to-end. Use the STAR format (Situation, Task, Action, Result).",
            "Structure your answer concisely: 20% Situation/Task (impact & constraint), 60% Action (logs, reproduction, root cause, fix, test added), 20% Measurable Result (e.g., latency/error reduction).",
            "Interviewers look for systematic debugging, ownership without blame, and preventive tests/monitoring afterward.",
            "Situation: Timeout spikes -> Task: Isolate bottleneck -> Action: Added EF Core projection & missing composite index -> Result: p95 dropped from 2.4s to 120ms.",
            ["What safeguard did you add so the bug could not regress?"])
    ];

    public static IReadOnlyList<QuestionTemplate> SelectRelevant(
        IReadOnlyCollection<string> jobTechnologies,
        QuestionDifficulty? preferredDifficulty,
        int maxCount)
    {
        var techJoined = string.Join(" ", jobTechnologies);

        var matchedTech = Templates
            .Where(t => t.Category is not (QuestionCategory.Behavioral or QuestionCategory.StarFormat or QuestionCategory.Hr or QuestionCategory.SystemDesign or QuestionCategory.Coding))
            .Where(t => t.MatchKeywords.Any(k => techJoined.Contains(k, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var coreAlwaysRelevant = Templates
            .Where(t => t.Category is QuestionCategory.Coding or QuestionCategory.SystemDesign or QuestionCategory.StarFormat)
            .ToList();

        var combined = matchedTech
            .Concat(coreAlwaysRelevant)
            .Distinct()
            .Where(t => !preferredDifficulty.HasValue || t.Difficulty == preferredDifficulty.Value || matchedTech.Count < 4)
            .Take(maxCount)
            .ToList();

        return combined.Count > 0 ? combined : Templates.Take(maxCount).ToList();
    }
}