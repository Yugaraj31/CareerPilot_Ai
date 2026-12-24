using CareerPilot.Infrastructure.FileStorage;

namespace CareerPilot.Tests;

public class DocumentExportTests
{
    [Fact]
    public void ExportToPdf_GeneratesValidPdfBytes()
    {
        var service = new DocumentExportService();

        var bytes = service.ExportToPdf("Yugaraj - .NET Full Stack Developer", "Skills: C#, ASP.NET Core, MySQL, React.");

        Assert.True(bytes.Length > 100);
        Assert.Equal((byte)'%', bytes[0]);
        Assert.Equal((byte)'P', bytes[1]);
        Assert.Equal((byte)'D', bytes[2]);
        Assert.Equal((byte)'F', bytes[3]);
    }

    [Fact]
    public async Task ExportToDocx_GeneratesValidDocxReadableByExtractor()
    {
        var exportService = new DocumentExportService();
        var extractor = new DocumentTextExtractor();

        var bytes = exportService.ExportToDocx("Tailored Resume", "Built scalable ASP.NET Core Web APIs.");
        using var stream = new MemoryStream(bytes);
        var extracted = await extractor.ExtractTextAsync(stream, ".docx");

        Assert.Contains("Tailored Resume", extracted);
        Assert.Contains("ASP.NET Core Web APIs", extracted);
    }
}