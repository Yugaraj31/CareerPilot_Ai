using CareerPilot.Infrastructure.FileStorage;
using CareerPilot.Infrastructure.Services;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CareerPilot.Tests;

public class ResumeIntelligenceTests
{
    [Fact]
    public async Task DocumentTextExtractor_ExtractsText_FromValidDocxStream()
    {
        using var stream = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document, true))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document(
                new Body(
                    new Paragraph(new Run(new Text("Yugaraj - .NET Full Stack Developer"))),
                    new Paragraph(new Run(new Text("Skills: C#, ASP.NET Core, EF Core, MySQL, React")))));
        }

        var extractor = new DocumentTextExtractor();
        var text = await extractor.ExtractTextAsync(stream, ".docx");

        Assert.Contains(".NET Full Stack Developer", text);
        Assert.Contains("ASP.NET Core", text);
    }

    [Fact]
    public void FallbackAnalyzer_ExtractsKnownSkillsAndDetectsMissingSections()
    {
        const string sample = """
            Yugaraj Dev | dev@example.com
            Senior .NET Full Stack Developer with 3.5 years experience in C#, ASP.NET Core, EF Core, MySQL, React, TypeScript.
            """;

        var analysis = ResumeAnalyzerFallback.Analyze(sample);

        Assert.Contains("C#", analysis.Skills);
        Assert.Contains("ASP.NET Core", analysis.Skills);
        Assert.Contains("MySQL", analysis.Skills);
        Assert.Contains("React", analysis.Skills);
        Assert.Contains(analysis.MissingInformation, m => m.Contains("GitHub or LinkedIn", StringComparison.OrdinalIgnoreCase));
    }
}