using System.Collections.Generic;
using System.Net;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GIP.ImapFetchAgent;

/// <summary>
/// Worker that polls IMAP folders (Invoices_In, Orders_In, OrderConfirmations_In),
/// fetches unread messages, and pushes metadata + attachments to the cloud API.
/// On success: set \Seen and move to *_Processed. On repeated failure: move to *_Error.
/// </summary>
public class ImapFetchWorker : BackgroundService
{
    private readonly ImapFetchAgentOptions _options;
    private readonly CloudIngestClient _cloudClient;
    private readonly ILogger<ImapFetchWorker> _logger;

    private static readonly HashSet<string> InvoiceExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".xml", ".ubl" };
    private static readonly HashSet<string> OrderExtensions = new(StringComparer.OrdinalIgnoreCase) { ".xml", ".json", ".pdf" };
    private static readonly HashSet<string> OrderConfirmationExtensions = new(StringComparer.OrdinalIgnoreCase) { ".xml", ".pdf" };

    public ImapFetchWorker(
        IOptions<ImapFetchAgentOptions> options,
        CloudIngestClient cloudClient,
        ILogger<ImapFetchWorker> logger)
    {
        _options = options.Value;
        _cloudClient = cloudClient;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("IMAP Fetch Agent started. Poll interval: {Seconds}s", _options.PollIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IMAP Fetch Agent run failed.");
            }

            await Task.Delay(TimeSpan.FromSeconds(_options.PollIntervalSeconds), stoppingToken);
        }
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        if (_options.Mailboxes == null || _options.Mailboxes.Count == 0)
        {
            _logger.LogWarning("No IMAP mailboxes configured (ImapFetchAgent:Mailboxes). Skipping run.");
            return;
        }

        foreach (var mailbox in _options.Mailboxes)
        {
            if (string.IsNullOrEmpty(mailbox.ImapHost) || string.IsNullOrEmpty(mailbox.Username))
            {
                _logger.LogWarning("Mailbox UserId={UserId} missing ImapHost/Username. Skipping.", mailbox.UserId);
                continue;
            }

            try
            {
                await ProcessOneMailboxAsync(mailbox, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IMAP failed for UserId={UserId} ({Host}).", mailbox.UserId, mailbox.ImapHost);
            }
        }
    }

    private async Task ProcessOneMailboxAsync(ImapMailboxConfig mailbox, CancellationToken ct)
    {
        using var client = new ImapClient();
        await client.ConnectAsync(
            mailbox.ImapHost,
            mailbox.ImapPort,
            mailbox.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None,
            ct);

        client.AuthenticationMechanisms.Remove("XOAUTH2");
        await client.AuthenticateAsync(mailbox.Username, mailbox.Password, ct);

        var inbox = client.Inbox;
        await inbox.OpenAsync(FolderAccess.ReadWrite, ct);

        await ProcessFolderAsync(client, inbox, mailbox, mailbox.InvoicesInFolder, mailbox.InvoicesProcessedFolder, mailbox.InvoicesErrorFolder, "Invoices", InvoiceExtensions, ct);
        await ProcessFolderAsync(client, inbox, mailbox, mailbox.OrdersInFolder, mailbox.OrdersProcessedFolder, mailbox.OrdersErrorFolder, "Orders", OrderExtensions, ct);
        await ProcessFolderAsync(client, inbox, mailbox, mailbox.OrderConfirmationsInFolder, mailbox.OrderConfirmationsProcessedFolder, mailbox.OrderConfirmationsErrorFolder, "OrderConfirmations", OrderConfirmationExtensions, ct);

        await client.DisconnectAsync(true, ct);
    }

    private async Task ProcessFolderAsync(
        ImapClient client,
        IMailFolder inbox,
        ImapMailboxConfig mailbox,
        string inFolderName,
        string processedFolderName,
        string errorFolderName,
        string folderType,
        HashSet<string> allowedExtensions,
        CancellationToken ct)
    {
        IMailFolder? folder;
        try
        {
            folder = await ((ImapFolder)inbox).GetSubfolderAsync(inFolderName, ct);
        }
        catch (FolderNotFoundException)
        {
            _logger.LogWarning("Folder not found: {Folder}. Skipping.", inFolderName);
            return;
        }

        await folder.OpenAsync(FolderAccess.ReadWrite, ct);
        var uids = await folder.SearchAsync(SearchQuery.NotSeen, ct);
        if (uids.Count == 0)
        {
            await folder.CloseAsync(false, ct);
            return;
        }

        _logger.LogInformation("Folder {Folder}: {Count} unread message(s).", inFolderName, uids.Count);

        foreach (var uid in uids)
        {
            var retries = 0;
            var success = false;
            while (retries <= _options.MaxRetries && !success)
            {
                try
                {
                    var message = await folder.GetMessageAsync(uid, ct);
                    var messageId = message.MessageId ?? $"<{uid}.local>";
                    var attachments = new List<(string FileName, string? ContentType, Stream Stream)>();

                    foreach (var part in message.Attachments)
                    {
                        if (part is not MimePart mimePart)
                            continue;
                        var fileName = mimePart.FileName ?? mimePart.ContentType?.Name ?? "attachment";
                        var ext = Path.GetExtension(fileName);
                        if (!allowedExtensions.Contains(ext))
                            continue;
                        if (mimePart.Content == null)
                            continue;
                        var stream = new MemoryStream();
                        await mimePart.Content.DecodeToAsync(stream, ct);
                        stream.Position = 0;
                        attachments.Add((fileName, mimePart.ContentType?.MimeType, stream));
                    }

                    if (attachments.Count == 0)
                    {
                        _logger.LogWarning("Message {MessageId} has no allowed attachments; moving to error folder.", messageId);
                        await MoveToFolderAsync(client, folder, uid, errorFolderName, ct);
                        break;
                    }

                    var payload = new ImapIngestPayload
                    {
                        MessageId = messageId,
                        Subject = message.Subject ?? "",
                        From = message.From?.ToString() ?? "",
                        Body = message.TextBody ?? message.HtmlBody,
                        ReceivedDate = message.Date.UtcDateTime,
                        MailboxEmail = mailbox.MailboxEmail ?? mailbox.Username,
                        UserId = mailbox.UserId,
                        Attachments = attachments
                    };

                    HttpResponseMessage? response = null;
                    try
                    {
                        response = await _cloudClient.IngestAsync(folderType, payload, ct);
                    }
                    finally
                    {
                        foreach (var att in attachments)
                            await att.Stream.DisposeAsync();
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        await folder.AddFlagsAsync(uid, MessageFlags.Seen, true, ct);
                        await MoveToFolderAsync(client, folder, uid, processedFolderName, ct);
                        success = true;
                        _logger.LogInformation("Processed MessageId={MessageId} -> {Processed}.", messageId, processedFolderName);
                    }
                    else
                    {
                        retries++;
                        _logger.LogWarning("Cloud API returned {StatusCode} for MessageId={MessageId}, retry {Retry}/{Max}.", response.StatusCode, messageId, retries, _options.MaxRetries);
                        if (retries < _options.MaxRetries)
                            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, retries)), ct);
                    }
                }
                catch (Exception ex)
                {
                    retries++;
                    _logger.LogWarning(ex, "Process message failed, retry {Retry}/{Max}.", retries, _options.MaxRetries);
                    if (retries > _options.MaxRetries)
                    {
                        try
                        {
                            await MoveToFolderAsync(client, folder, uid, errorFolderName, ct);
                        }
                        catch (Exception moveEx)
                        {
                            _logger.LogError(moveEx, "Move to error folder failed.");
                        }
                        break;
                    }
                    await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, retries)), ct);
                }
            }
        }

        await folder.CloseAsync(false, ct);
    }

    private static async Task MoveToFolderAsync(ImapClient client, IMailFolder sourceFolder, UniqueId uid, string destinationFolderName, CancellationToken ct)
    {
        var inbox = client.Inbox;
        IMailFolder? dest;
        try
        {
            dest = await ((ImapFolder)inbox).GetSubfolderAsync(destinationFolderName, ct);
        }
        catch (FolderNotFoundException)
        {
            await ((ImapFolder)inbox).CreateAsync(destinationFolderName, true, ct);
            dest = await ((ImapFolder)inbox).GetSubfolderAsync(destinationFolderName, ct);
        }

        await dest.OpenAsync(FolderAccess.ReadWrite, ct);
        await sourceFolder.MoveToAsync(uid, dest, ct);
        await dest.CloseAsync(false, ct);
    }
}
