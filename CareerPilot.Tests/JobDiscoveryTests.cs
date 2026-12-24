using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Services;

namespace CareerPilot.Tests;

public class JobDiscoveryTests
{
    [Fact]
    public void ParseGreenhouseJson_ExtractsJobAndStripsHtml()
    {
        const string json = """
            {
              "jobs": [
                {
                  "id": 4201,
                  "title": "Senior .NET Engineer (Remote)",
                  "absolute_url": "https://boards.greenhouse.io/acme/jobs/4201",
                  "content": "<p>Build <strong>ASP.NET Core</strong> APIs and MySQL backends.</p>",
                  "location": { "name": "Remote - Global" }
                }
              ]
            }
            """;

        var items = PublicJobFeedParser.ParseGreenhouseJson(json, "Acme");

        Assert.Single(items);
        Assert.Equal("4201", items[0].ExternalJobId);
        Assert.Equal(JobRemoteType.Remote, items[0].RemoteType);
        Assert.Equal("Build ASP.NET Core APIs and MySQL backends.", items[0].Description);
    }

    [Fact]
    public void ParseRssOrAtomXml_BlocksXxeDoctype()
    {
        const string maliciousXml = """
            <?xml version="1.0"?>
            <!DOCTYPE foo [ <!ENTITY xxe SYSTEM "file:///etc/passwd"> ]>
            <rss><channel><item><title>&xxe;</title></item></channel></rss>
            """;

        Assert.ThrowsAny<Exception>(() => PublicJobFeedParser.ParseRssOrAtomXml(maliciousXml, "Test"));
    }

    [Fact]
    public async Task EnsureSafeExternalUrlAsync_RejectsLocalhostAndMetadataIp()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            PublicJobFeedParser.EnsureSafeExternalUrlAsync("http://localhost:11434/api/tags"));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            PublicJobFeedParser.EnsureSafeExternalUrlAsync("http://169.254.169.254/latest/meta-data/"));
    }
}