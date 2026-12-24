using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.DTOs;

public sealed record ResumeSummaryDto(
    Guid Id,
    string Title,
    string OriginalFileName,
    long FileSizeBytes,
    bool IsPrimary,
    int VersionCount,
    int? LatestScore,
    DateTime CreatedAtUtc);

public sealed record ResumeAnalysisDto(
    int OverallScore,
    string Summary,
    string? ExperienceSummary,
    string? EducationSummary,
    IReadOnlyList<string> ExtractedSkills,
    IReadOnlyList<string> Projects,
    IReadOnlyList<string> MissingInformation,
    IReadOnlyList<string> Suggestions,
    bool UsedAI,
    DateTime AnalyzedAtUtc);

public sealed record ResumeDetailDto(
    Guid Id,
    string Title,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    bool IsPrimary,
    string ExtractedText,
    IReadOnlyList<string> ExtractedSkills,
    ResumeAnalysisDto? Analysis,
    DateTime CreatedAtUtc);