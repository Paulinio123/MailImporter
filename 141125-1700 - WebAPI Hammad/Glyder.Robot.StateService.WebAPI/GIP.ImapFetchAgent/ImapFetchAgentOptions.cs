namespace GIP.ImapFetchAgent;

/// <summary>
/// Configuration for the IMAP Fetch Agent (on-premises).
/// Supports multiple users/mailboxes: each with its own Exchange server (host, username, password).
/// </summary>
public class ImapFetchAgentOptions
{
    public const string SectionName = "ImapFetchAgent";

    /// <summary>Poll interval in seconds.</summary>
    public int PollIntervalSeconds { get; set; } = 300;

    /// <summary>Max retries before moving to _Error folder.</summary>
    public int MaxRetries { get; set; } = 5;

    /// <summary>Cloud API base URL (e.g. https://api.example.com).</summary>
    public string CloudApiBaseUrl { get; set; } = "";

    /// <summary>Optional API key header (e.g. X-Api-Key).</summary>
    public string? CloudApiKey { get; set; }

    /// <summary>One entry per user/mailbox. Each user has their own Exchange host, username, password.</summary>
    public List<ImapMailboxConfig> Mailboxes { get; set; } = new();
}

/// <summary>
/// One IMAP/Exchange mailbox (one user's connection).
/// </summary>
public class ImapMailboxConfig
{
    /// <summary>User ID in the cloud app (so ingested emails are linked to this user).</summary>
    public int UserId { get; set; }

    /// <summary>IMAP host (e.g. exchange.company.local).</summary>
    public string ImapHost { get; set; } = "";

    public int ImapPort { get; set; } = 993;
    public bool UseSsl { get; set; } = true;

    /// <summary>IMAP login (e.g. user@company.local).</summary>
    public string Username { get; set; } = "";

    public string Password { get; set; } = "";

    /// <summary>Mailbox email sent to cloud in metadata (e.g. user@company.local).</summary>
    public string MailboxEmail { get; set; } = "";

    public string InvoicesInFolder { get; set; } = "Invoices_In";
    public string InvoicesProcessedFolder { get; set; } = "Invoices_Processed";
    public string InvoicesErrorFolder { get; set; } = "Invoices_Error";
    public string OrdersInFolder { get; set; } = "Orders_In";
    public string OrdersProcessedFolder { get; set; } = "Orders_Processed";
    public string OrdersErrorFolder { get; set; } = "Orders_Error";
    public string OrderConfirmationsInFolder { get; set; } = "OrderConfirmations_In";
    public string OrderConfirmationsProcessedFolder { get; set; } = "OrderConfirmations_Processed";
    public string OrderConfirmationsErrorFolder { get; set; } = "OrderConfirmations_Error";
}
