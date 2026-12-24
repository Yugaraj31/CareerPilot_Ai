using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.DTOs;

public sealed record TailorResumeRequestDto(
    Guid JobPostingId,
    string? AdditionalNotes);

public sealed record UpdateResumeVersionRequestDto(
    string VersionLabel,
    string ContentText,
    string? CoverLetterText);

public sealed record ResumeVersionSummaryDto(
    Guid Id,
    int VersionNumber,
    string VersionLabel,
    Guid? JobPostingId,
    string? JobTitle,
    string? CompanyName,
    bool IsOriginal,
    bool HasCoverLetter,
    bool UsedAI,
    DateTime CreatedAtUtc);

public sealed record ResumeVersionDetailDto(
    Guid Id,
    Guid ResumeId,
    Guid? JobPostingId,
    string? JobTitle,
    string? CompanyName,
    int VersionNumber,
    string VersionLabel,
    bool IsOriginal,
    string ContentText,
    string? CoverLetterText,
    string? ChangesExplanation,
    IReadOnlyList<string> HighlightedKeywords,
    bool UsedAI,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);