using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GIP.ImapFetchAgent;

/// <summary>
/// Sends email metadata + attachments to the cloud ingest API (multipart/form-data).
/// </summary>
public class CloudIngestClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CloudIngestClient> _logger;

    public CloudIngestClient(HttpClient httpClient, IConfiguration configuration, ILogger<CloudIngestClient> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// POST to /api/imap-ingest/{folderType} with metadata (JSON) + attachments.
    /// </summary>
    public async Task<HttpResponseMessage> IngestAsync(
        string folderType,
        ImapIngestPayload payload,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = _configuration["ImapFetchAgent:CloudApiBaseUrl"]?.TrimEnd('/') ?? "";
        var apiKey = _configuration["ImapFetchAgent:CloudApiKey"];
        var uri = folderType switch
        {
            "Invoices" => $"{baseUrl}/api/imap-ingest/invoices",
            "Orders" => $"{baseUrl}/api/imap-ingest/orders",
            "OrderConfirmations" => $"{baseUrl}/api/imap-ingest/orderconfirmations",
            _ => throw new ArgumentException($"Unknown folderType: {folderType}", nameof(folderType))
        };

        using var content = new MultipartFormDataContent();

        var metadataJson = JsonSerializer.Serialize(new
        {
            payload.MessageId,
            payload.Subject,
            payload.From,
            payload.Body,
            payload.ReceivedDate,
            payload.MailboxEmail,
            payload.UserId
        });
        content.Add(new StringContent(metadataJson, Encoding.UTF8, "application/json"), "metadata");

        foreach (var att in payload.Attachments)
        {
            var streamContent = new StreamContent(att.Stream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(att.ContentType ?? "application/octet-stream");
            content.Add(streamContent, "attachments", att.FileName ?? "attachment");
        }

        var request = new HttpRequestMessage(HttpMethod.Post, uri) { Content = content };
        if (!string.IsNullOrWhiteSpace(apiKey))
            request.Headers.TryAddWithoutValidation("X-Api-Key", apiKey);

        _logger.LogInformation("POST {Uri} MessageId={MessageId} Attachments={Count}", uri, payload.MessageId, payload.Attachments.Count);
        return await _httpClient.SendAsync(request, cancellationToken);
    }
}

public class ImapIngestPayload
{
    public string MessageId { get; set; } = "";
    public string Subject { get; set; } = "";
    public string From { get; set; } = "";
    public string? Body { get; set; }
    public DateTime ReceivedDate { get; set; }
    public string MailboxEmail { get; set; } = "";
    /// <summary>User ID in the cloud app (links this email to the correct user).</summary>
    public int? UserId { get; set; }
    public List<(string FileName, string? ContentType, Stream Stream)> Attachments { get; set; } = new();
}
