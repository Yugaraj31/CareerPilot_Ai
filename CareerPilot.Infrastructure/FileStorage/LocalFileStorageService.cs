using CareerPilot.Application.Interfaces;
using Microsoft.Extensions.Hosting;

namespace CareerPilot.Infrastructure.FileStorage;

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(IHostEnvironment environment)
    {
        _rootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "Storage", "Resumes"));
    }

    public async Task<string> SaveResumeAsync(
        Guid userId,
        Stream fileStream,
        string fileExtension,
        CancellationToken cancellationToken = default)
    {
        var userDir = Path.Combine(_rootPath, userId.ToString("N"));
        Directory.CreateDirectory(userDir);

        var fileName = $"{Guid.NewGuid():N}{fileExtension.ToLowerInvariant()}";
        var fullPath = Path.Combine(userDir, fileName);

        fileStream.Position = 0;
        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await fileStream.CopyToAsync(output, cancellationToken);

        return Path.Combine(userId.ToString("N"), fileName);
    }

    public Task DeleteFileAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return Task.CompletedTask;
        }

        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));
        if (!fullPath.StartsWith(_rootPath, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Invalid file storage path.");
        }

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}