using CareerPilot.Application.DTOs;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using MySqlX.XDevAPI.Common;

namespace CareerPilot.Infrastructure.Services;

public static class JobMatchCalculator
{
    public const string MatchDisclaimer =
        "This score is an internal compatibility estimate based on recorded profile/resume data and does not predict employer hiring decisions.";

    private static readonly Dictionary<string, string[]> RelatedSkillFamilies = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ASP.NET Core"] = [".NET", ".NET Core", ".NET 8", ".NET 10", "C#", "Web API"],
        [".NET Core"] = [".NET", "ASP.NET Core", ".NET 8", ".NET 10", "C#"],
        [".NET"] = [".NET Core", "ASP.NET Core", ".NET 8", ".NET 10", "C#"],
        ["Entity Framework Core"] = ["EF Core", "Entity Framework", "LINQ", "SQL"],
        ["EF Core"] = ["Entity Framework Core", "Entity Framework", "LINQ"],
        ["MySQL"] = ["SQL", "SQL Server", "PostgreSQL"],
        ["SQL Server"] = ["SQL", "MySQL", "PostgreSQL"],
        ["PostgreSQL"] = ["SQL", "MySQL", "SQL Server"],
        ["React"] = ["TypeScript", "JavaScript", "Frontend"],
        ["TypeScript"] = ["JavaScript", "React", "Angular"],
        ["REST API"] = ["Web API", "ASP.NET Core", "REST"]
    };

    public static JobMatchCalculationResult Calculate(
        CandidateProfile profile,
        Resume? resume,
        JobPosting job,
        ExtractedJobRequirements requirements)
    {
        var candidateSkills = profile.Skills.Select(s => s.Name)
            .Concat(resume?.Skills.Select(rs => rs.SkillName) ?? [])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var resumeAndSummaryText = string.Join(" ",
            profile.Summary ?? string.Empty,
            profile.CurrentJobTitle ?? string.Empty,
            string.Join(" ", profile.Experiences.Select(e => $"{e.JobTitle} {e.Description}")),
            resume?.ExtractedText ?? string.Empty);

        var allJobTech = requirements.RequiredSkills
            .Concat(requirements.Frameworks)
            .Concat(requirements.Databases)
            .Concat(requirements.CloudRequirements)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var matching = new List<string>();
        var partial = new List<string>();
        var missing = new List<string>();

        foreach (var reqSkill in allJobTech)
        {
            if (candidateSkills.Contains(reqSkill)
                || (!string.IsNullOrWhiteSpace(resumeAndSummaryText)
                    && resumeAndSummaryText.Contains(reqSkill, StringComparison.OrdinalIgnoreCase)))
            {
                matching.Add(reqSkill);
            }
            else if (HasRelatedSkill(reqSkill, candidateSkills))
            {
                partial.Add(reqSkill);
            }
            else
            {
                missing.Add(reqSkill);
            }
        }

        // 1. Technical Skills (35 pts)
        int skillsScore;
        if (allJobTech.Count == 0)
        {
            skillsScore = 28;
        }
        else
        {
            var earned = matching.Count + (partial.Count * 0.5m);
            skillsScore = (int)Math.Round(Math.Clamp(earned / allJobTech.Count, 0m, 1m) * 35m);
        }

        // 2. Experience (25 pts)
        var experienceGaps = new List<string>();
        int experienceScore;
        if (!requirements.RequiredExperienceYears.HasValue || requirements.RequiredExperienceYears.Value <= 0)
        {
            experienceScore = profile.TotalExperienceYears > 0 ? 22 : 15;
        }
        else if (profile.TotalExperienceYears >= requirements.RequiredExperienceYears.Value)
        {
            experienceScore = 25;
        }
        else
        {
            var ratio = profile.TotalExperienceYears / requirements.RequiredExperienceYears.Value;
            experienceScore = (int)Math.Round(Math.Clamp(ratio, 0m, 1m) * 25m);
            var gap = requirements.RequiredExperienceYears.Value - profile.TotalExperienceYears;
            experienceGaps.Add($"Job asks for {requirements.RequiredExperienceYears.Value:0.#}+ years; profile records {profile.TotalExperienceYears:0.#} years ({gap:0.#} yr gap).");
        }

        // 3. Responsibilities (15 pts)
        int responsibilitiesScore;
        if (requirements.Responsibilities.Count == 0)
        {
            responsibilitiesScore = 12;
        }
        else
        {
            var matchedResp = requirements.Responsibilities.Count(r =>
                r.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                 .Where(w => w.Length >= 4)
                 .Any(w => resumeAndSummaryText.Contains(w, StringComparison.OrdinalIgnoreCase)));
            responsibilitiesScore = (int)Math.Round(((decimal)matchedResp / requirements.Responsibilities.Count) * 15m);
        }

        // 4. Education & Certifications (10 pts)
        int educationScore = 10;
        if (requirements.EducationRequirements.Count > 0 && profile.Education.Count == 0 && profile.Certifications.Count == 0)
        {
            educationScore = 4;
        }
        else if (profile.Education.Count == 0)
        {
            educationScore = 6;
        }

        // 5. Location & Preferences (10 pts)
        int locationScore = ScoreLocationAndPreferences(profile, job);

        // 6. Other Requirements / Architecture (5 pts)
        int otherScore = 5;
        if (requirements.ArchitectureRequirements.Count > 0)
        {
            var matchedArch = requirements.ArchitectureRequirements.Count(a =>
                candidateSkills.Contains(a) || resumeAndSummaryText.Contains(a, StringComparison.OrdinalIgnoreCase));
            otherScore = (int)Math.Round(((decimal)matchedArch / requirements.ArchitectureRequirements.Count) * 5m);
        }

        var overallScore = Math.Clamp(
            skillsScore + experienceScore + responsibilitiesScore + educationScore + locationScore + otherScore,
            0,
            100);

        var strengths = new List<string>();
        if (matching.Count > 0)
        {
            strengths.Add($"Direct match on {matching.Count} required technologies: {string.Join(", ", matching.Take(6))}.");
        }
        if (experienceScore >= 20)
        {
            strengths.Add($"Experience level ({profile.TotalExperienceYears:0.#} yrs) aligns closely with role expectations.");
        }

        var suggestions = new List<string>();
        if (missing.Count > 0)
        {
            suggestions.Add($"Prepare study notes or highlight legitimate hands-on exposure for: {string.Join(", ", missing.Take(5))}.");
        }
        if (partial.Count > 0)
        {
            suggestions.Add($"Clarify transferable experience for partially matching skills: {string.Join(", ", partial.Take(4))}.");
        }
        if (experienceGaps.Count > 0)
        {
            suggestions.Add("Emphasize high-ownership architecture, debugging, and production delivery outcomes to offset years gap.");
        }

        return new JobMatchCalculationResult(
            OverallScore: overallScore,
            Breakdown: new MatchCriteriaBreakdownDto(
                skillsScore,
                experienceScore,
                responsibilitiesScore,
                educationScore,
                locationScore,
                otherScore),
            MatchingSkills: matching,
            PartiallyMatchingSkills: partial,
            MissingSkills: missing,
            ExperienceGaps: experienceGaps,
            CandidateStrengths: strengths,
            Suggestions: suggestions);
    }

    private static bool HasRelatedSkill(string requiredSkill, HashSet<string> candidateSkills)
    {
        if (!RelatedSkillFamilies.TryGetValue(requiredSkill, out var related))
        {
            return false;
        }

        return related.Any(candidateSkills.Contains);
    }

    private static int ScoreLocationAndPreferences(CandidateProfile profile, JobPosting job)
    {
        var prefs = profile.Preferences;
        if (prefs is null)
        {
            return 7;
        }

        var score = 5;
        if (prefs.RemotePreference == RemotePreference.Any
            || job.RemoteType == JobRemoteType.Unknown
            || (prefs.RemotePreference == RemotePreference.Remote && job.RemoteType == JobRemoteType.Remote)
            || (prefs.RemotePreference == RemotePreference.Hybrid && job.RemoteType is JobRemoteType.Hybrid or JobRemoteType.Remote)
            || (prefs.RemotePreference == RemotePreference.Onsite && job.RemoteType == JobRemoteType.Onsite))
        {
            score += 3;
        }

        if (string.IsNullOrWhiteSpace(job.Location)
            || string.IsNullOrWhiteSpace(prefs.PreferredJobLocations)
            || prefs.PreferredJobLocations.Contains(job.Location, StringComparison.OrdinalIgnoreCase)
            || (!string.IsNullOrWhiteSpace(job.Country)
                && !string.IsNullOrWhiteSpace(profile.CountryPreference)
                && profile.CountryPreference.Contains(job.Country, StringComparison.OrdinalIgnoreCase)))
        {
            score += 2;
        }

        return score;
    }
}

public sealed record JobMatchCalculationResult(
    int OverallScore,
    MatchCriteriaBreakdownDto Breakdown,
    IReadOnlyList<string> MatchingSkills,
    IReadOnlyList<string> PartiallyMatchingSkills,
    IReadOnlyList<string> MissingSkills,
    IReadOnlyList<string> ExperienceGaps,
    IReadOnlyList<string> CandidateStrengths,
    IReadOnlyList<string> Suggestions);