using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public interface IDocumentTextExtractor
{
    Task<string> ExtractTextAsync(Stream fileStream, string fileExtension, CancellationToken cancellationToken = default);
}

public interface IFileStorageService
{
    Task<string> SaveResumeAsync(Guid userId, Stream fileStream, string fileExtension, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string relativePath, CancellationToken cancellationToken = default);
}

public interface IResumeService
{
    Task<ResumeDetailDto> UploadAsync(
        Guid userId,
        Stream fileStream,
        string originalFileName,
        string contentType,
        long fileSizeBytes,
        string? title,
        bool setAsPrimary,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResumeSummaryDto>> ListAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ResumeDetailDto> GetByIdAsync(Guid userId, Guid resumeId, CancellationToken cancellationToken = default);
    Task<ResumeAnalysisDto> AnalyzeAsync(Guid userId, Guid resumeId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid resumeId, CancellationToken cancellationToken = default);
}