using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Infrastructure.Services;

public sealed record DiscoveredJobItem(
    string ExternalJobId,
    string CompanyName,
    string Title,
    string Description,
    string? Location,
    JobRemoteType RemoteType,
    string? OriginalUrl);

public static class PublicJobFeedParser
{
    public static async Task EnsureSafeExternalUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
        {
            throw new ArgumentException("Feed URL must be an absolute http or https URL.");
        }

        if (uri.IsLoopback || string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Localhost URLs are not permitted for external feeds.");
        }

        var addresses = await Dns.GetHostAddressesAsync(uri.Host, cancellationToken);
        foreach (var ip in addresses)
        {
            if (IPAddress.IsLoopback(ip) || IsPrivateOrLinkLocal(ip))
            {
                throw new ArgumentException("Private or internal IP addresses are not permitted.");
            }
        }
    }

    public static IReadOnlyList<DiscoveredJobItem> ParseGreenhouseJson(string json, string companyName)
    {
        var payload = JsonSerializer.Deserialize<GreenhouseResponse>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (payload?.Jobs is null) return [];

        return payload.Jobs
            .Where(j => !string.IsNullOrWhiteSpace(j.Title))
            .Select(j =>
            {
                var location = j.Location?.Name?.Trim();
                var plainDesc = StripHtml(j.Content);
                return new DiscoveredJobItem(
                    ExternalJobId: j.Id.ToString(),
                    CompanyName: companyName,
                    Title: j.Title!.Trim(),
                    Description: string.IsNullOrWhiteSpace(plainDesc) ? j.Title.Trim() : plainDesc,
                    Location: location,
                    RemoteType: DetectRemoteType(j.Title, location),
                    OriginalUrl: j.AbsoluteUrl);
            })
            .ToList();
    }

    public static IReadOnlyList<DiscoveredJobItem> ParseLeverJson(string json, string companyName)
    {
        var items = JsonSerializer.Deserialize<List<LeverPosting>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (items is null) return [];

        return items
            .Where(j => !string.IsNullOrWhiteSpace(j.Text))
            .Select(j =>
            {
                var location = j.Categories?.Location?.Trim();
                var desc = !string.IsNullOrWhiteSpace(j.DescriptionPlain)
                    ? j.DescriptionPlain.Trim()
                    : StripHtml(j.Description);
                return new DiscoveredJobItem(
                    ExternalJobId: j.Id ?? j.Text!.Trim(),
                    CompanyName: companyName,
                    Title: j.Text!.Trim(),
                    Description: string.IsNullOrWhiteSpace(desc) ? j.Text.Trim() : desc,
                    Location: location,
                    RemoteType: DetectRemoteType(j.Text, location),
                    OriginalUrl: j.HostedUrl);
            })
            .ToList();
    }

    public static IReadOnlyList<DiscoveredJobItem> ParseRssOrAtomXml(string xmlContent, string companyName)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using var stringReader = new StringReader(xmlContent);
        using var xmlReader = XmlReader.Create(stringReader, settings);
        var doc = XDocument.Load(xmlReader);
        var root = doc.Root;
        if (root is null) return [];

        var results = new List<DiscoveredJobItem>();

        // RSS 2.0 <item>
        foreach (var item in root.Descendants().Where(e => e.Name.LocalName == "item"))
        {
            var title = item.Elements().FirstOrDefault(e => e.Name.LocalName == "title")?.Value?.Trim();
            var link = item.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Value?.Trim();
            var guid = item.Elements().FirstOrDefault(e => e.Name.LocalName == "guid")?.Value?.Trim() ?? link ?? title;
            var desc = StripHtml(item.Elements().FirstOrDefault(e => e.Name.LocalName == "description")?.Value);

            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(guid))
            {
                results.Add(new DiscoveredJobItem(guid, companyName, title, string.IsNullOrWhiteSpace(desc) ? title : desc, null, DetectRemoteType(title, desc), link));
            }
        }

        // Atom <entry>
        foreach (var entry in root.Descendants().Where(e => e.Name.LocalName == "entry"))
        {
            var title = entry.Elements().FirstOrDefault(e => e.Name.LocalName == "title")?.Value?.Trim();
            var link = entry.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Attribute("href")?.Value?.Trim();
            var id = entry.Elements().FirstOrDefault(e => e.Name.LocalName == "id")?.Value?.Trim() ?? link ?? title;
            var summary = StripHtml(
                entry.Elements().FirstOrDefault(e => e.Name.LocalName == "content")?.Value
                ?? entry.Elements().FirstOrDefault(e => e.Name.LocalName == "summary")?.Value);

            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(id))
            {
                results.Add(new DiscoveredJobItem(id, companyName, title, string.IsNullOrWhiteSpace(summary) ? title : summary, null, DetectRemoteType(title, summary), link));
            }
        }

        return results;
    }

    public static string StripHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;
        var decoded = WebUtility.HtmlDecode(html);
        var noTags = Regex.Replace(decoded, "<[^>]+>", " ");
        return Regex.Replace(noTags, @"\s+", " ").Trim();
    }

    private static JobRemoteType DetectRemoteType(string? title, string? locationOrDesc)
    {
        var combined = $"{title} {locationOrDesc}";
        if (combined.Contains("remote", StringComparison.OrdinalIgnoreCase)) return JobRemoteType.Remote;
        if (combined.Contains("hybrid", StringComparison.OrdinalIgnoreCase)) return JobRemoteType.Hybrid;
        return JobRemoteType.Unknown;
    }

    private static bool IsPrivateOrLinkLocal(IPAddress ip)
    {
        if (ip.AddressFamily == AddressFamily.InterNetworkV6)
        {
            return ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal;
        }

        var bytes = ip.GetAddressBytes();
        return bytes[0] == 10
            || bytes[0] == 127
            || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
            || (bytes[0] == 192 && bytes[1] == 168)
            || (bytes[0] == 169 && bytes[1] == 254);
    }

    private sealed class GreenhouseResponse
    {
        [JsonPropertyName("jobs")]
        public List<GreenhouseJob>? Jobs { get; set; }
    }

    private sealed class GreenhouseJob
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("title")]
        public string? Title { get; set; }
        [JsonPropertyName("absolute_url")]
        public string? AbsoluteUrl { get; set; }
        [JsonPropertyName("content")]
        public string? Content { get; set; }
        [JsonPropertyName("location")]
        public GreenhouseLocation? Location { get; set; }
    }

    private sealed class GreenhouseLocation
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    private sealed class LeverPosting
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("text")]
        public string? Text { get; set; }
        [JsonPropertyName("hostedUrl")]
        public string? HostedUrl { get; set; }
        [JsonPropertyName("descriptionPlain")]
        public string? DescriptionPlain { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("categories")]
        public LeverCategories? Categories { get; set; }
    }

    private sealed class LeverCategories
    {
        [JsonPropertyName("location")]
        public string? Location { get; set; }
    }
}