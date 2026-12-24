using System.Text.RegularExpressions;

namespace CareerPilot.Infrastructure.Services;

public static class ResumeAnalyzerFallback
{
    private static readonly string[] KnownSkills =
    [
        "C#", ".NET", ".NET Core", "ASP.NET Core", "Entity Framework", "EF Core",
        "SQL", "MySQL", "SQL Server", "PostgreSQL", "Oracle", "LINQ",
        "React", "Angular", "TypeScript", "JavaScript", "HTML", "CSS", "Tailwind",
        "Docker", "Git", "Azure", "AWS", "REST API", "Microservices", "xUnit", "Redis"
    ];

    public static FallbackAnalysisResult Analyze(string resumeText)
    {
        var skills = KnownSkills
            .Where(skill => ContainsKeyword(resumeText, skill))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var missing = new List<string>();
        var suggestions = new List<string>();

        if (!Regex.IsMatch(resumeText, @"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}"))
        {
            missing.Add("Email address not clearly detected.");
        }

        if (!resumeText.Contains("github", StringComparison.OrdinalIgnoreCase)
            && !resumeText.Contains("linkedin", StringComparison.OrdinalIgnoreCase))
        {
            missing.Add("GitHub or LinkedIn profile link not detected.");
            suggestions.Add("Add clickable GitHub and LinkedIn profile URLs in your resume header.");
        }

        if (!resumeText.Contains("project", StringComparison.OrdinalIgnoreCase))
        {
            missing.Add("Dedicated Projects section not clearly labeled.");
            suggestions.Add("Include 2–3 measurable software projects with stack and outcomes.");
        }

        if (!Regex.IsMatch(resumeText, @"\b\d+%|\b\d+\+|\b\d+\s*(years|yrs)\b", RegexOptions.IgnoreCase))
        {
            suggestions.Add("Quantify impact with metrics (latency improvements, test coverage, or delivery time).");
        }

        if (skills.Count < 5)
        {
            suggestions.Add("List core backend, database, and frontend technologies clearly in a Skills section.");
        }

        var score = Math.Clamp(45 + (skills.Count * 4) - (missing.Count * 8), 25, 90);

        return new FallbackAnalysisResult(
            OverallScore: score,
            Summary: $"Baseline analysis (AI unavailable): detected {skills.Count} technical skills across {resumeText.Length} extracted characters.",
            ExperienceSummary: resumeText.Contains("experience", StringComparison.OrdinalIgnoreCase) ? "Experience section detected." : "Experience section not explicitly labeled.",
            EducationSummary: Regex.IsMatch(resumeText, @"\b(b\.?tech|b\.?e|bachelor|master|m\.?sc|degree|university)\b", RegexOptions.IgnoreCase) ? "Education details detected." : "Education section not clearly detected.",
            Skills: skills,
            Projects: [],
            MissingInformation: missing,
            Suggestions: suggestions);
    }

    private static bool ContainsKeyword(string text, string keyword)
    {
        if (keyword == "C#")
        {
            return Regex.IsMatch(text, @"(?<![A-Za-z0-9])C#(?![A-Za-z0-9])", RegexOptions.IgnoreCase);
        }

        if (keyword.StartsWith('.'))
        {
            return text.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }

        return Regex.IsMatch(text, $@"\b{Regex.Escape(keyword)}\b", RegexOptions.IgnoreCase);
    }

    public sealed record FallbackAnalysisResult(
        int OverallScore,
        string Summary,
        string ExperienceSummary,
        string EducationSummary,
        IReadOnlyList<string> Skills,
        IReadOnlyList<string> Projects,
        IReadOnlyList<string> MissingInformation,
        IReadOnlyList<string> Suggestions);
}