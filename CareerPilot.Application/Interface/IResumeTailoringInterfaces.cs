using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public sealed record ExportedDocumentResult(byte[] Content, string FileName, string ContentType);

public interface IDocumentExportService
{
    byte[] ExportToPdf(string documentTitle, string bodyText);
    byte[] ExportToDocx(string documentTitle, string bodyText);
}

public interface IResumeTailoringService
{
    Task<ResumeVersionDetailDto> TailorForJobAsync(Guid userId, Guid resumeId, TailorResumeRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ResumeVersionSummaryDto>> ListVersionsAsync(Guid userId, Guid resumeId, CancellationToken cancellationToken = default);
    Task<ResumeVersionDetailDto> GetVersionAsync(Guid userId, Guid resumeId, Guid versionId, CancellationToken cancellationToken = default);
    Task<ResumeVersionDetailDto> UpdateVersionAsync(Guid userId, Guid resumeId, Guid versionId, UpdateResumeVersionRequestDto request, CancellationToken cancellationToken = default);
    Task<ExportedDocumentResult> ExportVersionPdfAsync(Guid userId, Guid resumeId, Guid versionId, bool includeCoverLetter = false, CancellationToken cancellationToken = default);
    Task<ExportedDocumentResult> ExportVersionDocxAsync(Guid userId, Guid resumeId, Guid versionId, bool includeCoverLetter = false, CancellationToken cancellationToken = default);
}