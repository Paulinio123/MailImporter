using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TaskEntity = GIP.Core.DataModels.Entities.Task;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services.Hubs;
using GIP.Core.Services;
using static GIP.Core.Services.Gmail.GmailEmailService;

namespace GIP.Core.Services.Gmail
{
    public class EmailFetchBackgroundService : BackgroundService
    {
        private readonly ILogger<EmailFetchBackgroundService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private static readonly SemaphoreSlim _lock = new(1, 1); // Prevent concurrent runs
        private readonly SemaphoreSlim _invoiceProcessingLock; // Limit concurrent invoice processing

        public EmailFetchBackgroundService(
            ILogger<EmailFetchBackgroundService> logger,
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _configuration = configuration;

            var maxConcurrent = _configuration.GetValue("InvoiceProcessing:MaxConcurrent", 5);
            if (maxConcurrent < 1) maxConcurrent = 1;
            _invoiceProcessingLock = new SemaphoreSlim(maxConcurrent, maxConcurrent);
        }

        protected override async System.Threading.Tasks.Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Allow disabling Gmail background polling entirely (when moving to push mode)
            var enablePolling = _configuration.GetValue("GmailFetch:EnableBackgroundPolling", true);

            while (!stoppingToken.IsCancellationRequested && enablePolling)
            {
                await _lock.WaitAsync(stoppingToken); // prevent overlapping runs

                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();
                    var gmailService = scope.ServiceProvider.GetRequiredService<GmailEmailService>();
                    var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<GmailEmailHub>>();
                    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                    var appBaseUrl = configuration["AppBaseUrl"]?.TrimEnd('/') ?? string.Empty;

                    var gmailMailboxes = await dbContext.MailBoxes
                        .Where(m => m.Type == "gmail" && m.Status == "active")
                        .ToListAsync(stoppingToken);

                    foreach (var mailbox in gmailMailboxes)
                    {
                        try
                        {
                            var userEmail = mailbox.Email;
                            var accessToken = await EnsureValidAccessTokenAsync(mailbox, dbContext, stoppingToken);

                            if (string.IsNullOrEmpty(accessToken))
                            {
                                _logger.LogWarning("⚠️ Skipping {UserEmail}: no valid Gmail token.", userEmail);
                                continue;
                            }

                            var importLabelId = GetImportFolderId(mailbox) ?? "INBOX";
                            _logger.LogInformation("⏳ Fetching emails for {UserEmail} from folder {Label}...", userEmail, importLabelId);
                            var (emails, _) = await gmailService.GetEmailsByLabelAsync(accessToken, importLabelId, userEmail, 1, 20);

                            foreach (var emailDto in emails)
                            {
                                if (await dbContext.Emails.AnyAsync(e => e.GmailMessageId == emailDto.Id, stoppingToken))
                                    continue;

                                var emailEntity = new EmailEntity
                                {
                                    GmailMessageId = emailDto.Id!,
                                    UserEmail = userEmail,
                                    From = emailDto.From ?? string.Empty,
                                    Subject = emailDto.Subject ?? string.Empty,
                                    Message = emailDto.Message ?? string.Empty,
                                    ReceivedDateTime = emailDto.ReceivedAt ?? DateTime.UtcNow,
                                    FetchedAt = DateTime.UtcNow
                                };

                                var safeUserEmail = userEmail.Replace("@", "_").Replace(".", "_");
                                var folderPath = Path.Combine("GmailAttachments", safeUserEmail);
                                Directory.CreateDirectory(folderPath);

                                foreach (var attachment in emailDto.Attachments)
                                {
                                    if (string.IsNullOrEmpty(attachment.Base64Content)) continue;

                                    // Sanitize filename
                                    var safeFileName = SanitizeFileName(attachment.Name ?? "attachment");
                                    var filePath = Path.Combine(folderPath, safeFileName);

                                    // Handle duplicate filenames
                                    filePath = GetUniqueFilePath(filePath);

                                    if (!File.Exists(filePath))
                                    {
                                        var fileBytes = Convert.FromBase64String(attachment.Base64Content);
                                        await File.WriteAllBytesAsync(filePath, fileBytes, stoppingToken);
                                    }

                                    emailEntity.Attachments.Add(new AttachmentEntity
                                    {
                                        Name = safeFileName,
                                        Size = attachment.Size,
                                        Url = $"{appBaseUrl}/GmailAttachments/{safeUserEmail}/{Uri.EscapeDataString(safeFileName)}"
                                    });
                                }

                                dbContext.Emails.Add(emailEntity);
                                
                                // Save to get the emailEntity.Id before processing invoices
                                await dbContext.SaveChangesAsync(stoppingToken);

                                await hubContext.Clients.All.SendAsync("ReceiveGmailEmail", new
                                {
                                    Id = emailEntity.GmailMessageId,
                                    From = emailEntity.From,
                                    Subject = emailEntity.Subject,
                                    // We no longer store or send full mail body; only metadata + attachments
                                    Attachments = emailEntity.Attachments.Select(a => new
                                    {
                                        a.Name,
                                        a.Size,
                                        a.Url
                                    })
                                }, cancellationToken: stoppingToken);

                                // ✅ Process PDF attachments (single or merge when 2+ PDFs)
                                var pdfList = emailEntity.Attachments?.Where(a => a.Name != null && a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)).ToList();
                                if (pdfList != null && pdfList.Any())
                                {
                                    var pdfTuples = new List<(int AttachmentId, string FilePath, string AttachmentName)>();
                                    foreach (var attachment in pdfList)
                                    {
                                        var sanitizedFileName = SanitizeFileName(attachment.Name ?? "attachment");
                                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments", safeUserEmail, sanitizedFileName);
                                        if (!File.Exists(filePath))
                                        {
                                            var directory = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments", safeUserEmail);
                                            if (Directory.Exists(directory))
                                            {
                                                var matchingFile = Directory.GetFiles(directory).FirstOrDefault(f =>
                                                    Path.GetFileName(f).Equals(attachment.Name, StringComparison.OrdinalIgnoreCase) ||
                                                    Path.GetFileName(f).Equals(sanitizedFileName, StringComparison.OrdinalIgnoreCase));
                                                if (matchingFile != null) filePath = matchingFile;
                                            }
                                        }
                                        if (File.Exists(filePath))
                                            pdfTuples.Add((attachment.Id, filePath, attachment.Name ?? ""));
                                        else
                                            _logger.LogWarning("Attachment file not found: {Name}", attachment.Name);
                                    }
                                    if (pdfTuples.Count > 0)
                                    {
                                        var emailSubject = emailEntity.Subject;
                                        var senderEmail = emailEntity.From;
                                        _ = System.Threading.Tasks.Task.Run(async () =>
                                        {
                                            await _invoiceProcessingLock.WaitAsync(stoppingToken);
                                            try
                                            {
                                                using var invoiceScope = _scopeFactory.CreateScope();
                                                var invoiceService = invoiceScope.ServiceProvider.GetRequiredService<InvoiceProcessingService>();
                                                await invoiceService.ProcessEmailPdfAttachmentsAsync(emailEntity.Id, "gmail", emailSubject, senderEmail, pdfTuples);
                                                var emailMoveService = invoiceScope.ServiceProvider.GetService<IEmailMoveService>();
                                                if (emailMoveService != null)
                                                    await emailMoveService.MoveToProcessedFolderAsync("gmail", userEmail, emailEntity.GmailMessageId, null);
                                            }
                                            catch (Exception ex)
                                            {
                                                _logger.LogError(ex, "Error processing invoice(s) for email {EmailId}", emailEntity.Id);
                                            }
                                            finally
                                            {
                                                _invoiceProcessingLock.Release();
                                            }
                                        }, stoppingToken);
                                    }
                                }
                            }

                            _logger.LogInformation("✅ Successfully fetched {Count} emails for {UserEmail}",
                                emails.Count(), userEmail);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("❌ Error fetching emails for {Email}: {Message}",
                                mailbox.Email, ex.Message);

                            var message = (ex.Message + " " + (ex.InnerException?.Message ?? "")).ToLowerInvariant();
                            if (ex.Message.Contains("API has not been used") ||
                                ex.Message.Contains("is disabled"))
                            {
                                _logger.LogWarning("⚠️ Marking {Email} as inactive due to API access issue",
                                    mailbox.Email);
                                mailbox.Status = "inactive";
                                await dbContext.SaveChangesAsync(stoppingToken);
                            }
                            else if (message.Contains("insufficient authentication scopes") ||
                                     message.Contains("forbidden") && message.Contains("scope"))
                            {
                                _logger.LogWarning(
                                    "⚠️ Gmail token for {Email} has insufficient scopes. Clearing tokens – user must reconnect Gmail (re-authorize) to grant required scopes.",
                                    mailbox.Email);
                                mailbox.GmailAccessToken = null;
                                mailbox.GmailRefreshToken = null;
                                mailbox.GmailTokenExpiry = null;
                                mailbox.UpdatedAt = DateTime.UtcNow;
                                await dbContext.SaveChangesAsync(stoppingToken);
                            }

                            continue;
                        }
                    }

                    await dbContext.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError("❌ Background email fetch error: {Message}", ex.Message);
                }
                finally
                {
                    _lock.Release();
                }

                var pollSeconds = _configuration.GetValue("GmailFetch:PollIntervalSeconds", 300);
                if (pollSeconds < 60) pollSeconds = 60; // minimum 1 minute
                await System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(pollSeconds), stoppingToken);
            }
        }

        // Sanitize filename by replacing invalid characters
        private static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "attachment";

            // Get invalid characters for file names
            var invalidChars = Path.GetInvalidFileNameChars();

            // Replace invalid characters with underscore
            var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));

            // Also replace some additional problematic characters
            sanitized = sanitized.Replace("|", "_")
                                 .Replace(":", "_")
                                 .Replace("*", "_")
                                 .Replace("?", "_")
                                 .Replace("\"", "_")
                                 .Replace("<", "_")
                                 .Replace(">", "_");

            // Limit length to avoid path too long errors
            if (sanitized.Length > 200)
            {
                var extension = Path.GetExtension(sanitized);
                var nameWithoutExt = Path.GetFileNameWithoutExtension(sanitized);
                sanitized = nameWithoutExt.Substring(0, 200 - extension.Length) + extension;
            }

            return sanitized;
        }

        // Get unique file path if file already exists
        private static string GetUniqueFilePath(string filePath)
        {
            if (!File.Exists(filePath))
                return filePath;

            var directory = Path.GetDirectoryName(filePath);
            var fileName = Path.GetFileNameWithoutExtension(filePath);
            var extension = Path.GetExtension(filePath);

            int counter = 1;
            string newPath;

            do
            {
                newPath = Path.Combine(directory ?? "", $"{fileName}_{counter}{extension}");
                counter++;
            }
            while (File.Exists(newPath));

            return newPath;
        }

        private static string? GetImportFolderId(MailBox mailbox)
        {
            if (!string.IsNullOrWhiteSpace(mailbox.ImportFolderId))
                return mailbox.ImportFolderId.Trim();
            if (string.IsNullOrEmpty(mailbox.ImportFolderIds))
                return null;
            try
            {
                var arr = JsonSerializer.Deserialize<string[]>(mailbox.ImportFolderIds);
                return arr != null && arr.Length > 0 ? arr[0].Trim() : null;
            }
            catch { return null; }
        }

        private static async Task<string?> EnsureValidAccessTokenAsync(
            MailBox mailbox,
            DataContext dbContext,
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(mailbox.GmailAccessToken) &&
                mailbox.GmailTokenExpiry.HasValue &&
                mailbox.GmailTokenExpiry.Value > DateTime.UtcNow.AddMinutes(5))
            {
                return mailbox.GmailAccessToken;
            }

            if (string.IsNullOrEmpty(mailbox.GmailRefreshToken))
                return null;

            var payload = new Dictionary<string, string>
            {
                { "client_id", mailbox.ClientId },
                { "client_secret", mailbox.ClientSecret },
                { "refresh_token", mailbox.GmailRefreshToken },
                { "grant_type", "refresh_token" }
            };

            using var http = new HttpClient();
            var response = await http.PostAsync("https://oauth2.googleapis.com/token",
                new FormUrlEncodedContent(payload), cancellationToken);
            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                return null;

            var tokenData = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
            var accessToken = tokenData?["access_token"]?.ToString();
            var newRefreshToken = tokenData?.ContainsKey("refresh_token") == true
                ? tokenData["refresh_token"]?.ToString()
                : null;

            var expiresIn = 3600;
            if (tokenData?.TryGetValue("expires_in", out var expiresRaw) == true)
            {
                if (expiresRaw is JsonElement element && element.ValueKind == JsonValueKind.Number)
                {
                    expiresIn = element.TryGetInt32(out var parsed) ? parsed : 3600;
                }
                else
                {
                    expiresIn = Convert.ToInt32(expiresRaw?.ToString());
                }
            }

            if (string.IsNullOrEmpty(accessToken))
                return null;

            mailbox.GmailAccessToken = accessToken;
            mailbox.GmailTokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn);
            if (!string.IsNullOrEmpty(newRefreshToken))
            {
                mailbox.GmailRefreshToken = newRefreshToken;
            }
            mailbox.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync(cancellationToken);
            return accessToken;
        }
    }
}


////using Microsoft.Extensions.DependencyInjection;
////using Microsoft.Extensions.Hosting;
////using Microsoft.Extensions.Logging;
////using Microsoft.Graph.Models;
////using GIP.WebApi.Controllers;
////using GIP.Core.Models;
////using System;
////using System.Threading;
////using System.Threading.Tasks;

////namespace GIP.Core.Services.Gmail
////{
////    public class EmailFetchBackgroundService : BackgroundService
////    {
////        private readonly ILogger<EmailFetchBackgroundService> _logger;
////        private readonly IServiceScopeFactory _scopeFactory;

////        public EmailFetchBackgroundService(
////            ILogger<EmailFetchBackgroundService> logger,
////            IServiceScopeFactory scopeFactory)
////        {
////            _logger = logger;
////            _scopeFactory = scopeFactory;
////        }

////        //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
////        //{
////        //    while (!stoppingToken.IsCancellationRequested)
////        //    {
////        //        try
////        //        {
////        //            foreach (var user in GmailAuthController._credentialStore)
////        //            {
////        //                using var scope = _scopeFactory.CreateScope();
////        //                var gmailService = scope.ServiceProvider.GetRequiredService<GmailEmailService>();

////        //                var userEmail = user.Key;
////        //                var (_, _, accessToken) = user.Value;

////        //                _logger.LogInformation($"⏳ Fetching emails for {userEmail}...");

////        //                var emails = await gmailService.GetEmailsByLabelAsync(accessToken, "INBOX", 10);
////        //                Console.WriteLine(emails);
////        //                // 👉 Ab yahan tum save to DB, process, or SignalR push kar sakte ho
////        //                _logger.LogInformation($"✅ {userEmail}: {emails.Count()} emails fetched");
////        //            }
////        //        }
////        //        catch (Exception ex)
////        //        {
////        //            _logger.LogError($"❌ Background email fetch error: {ex.Message}");
////        //        }

////        //        await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
////        //    }
////        //}
////        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
////        {
////            while (!stoppingToken.IsCancellationRequested)
////            {
////                try
////                {
////                    foreach (var user in GmailAuthController._credentialStore)
////                    {
////                        using var scope = _scopeFactory.CreateScope();
////                        var gmailService = scope.ServiceProvider.GetRequiredService<GmailEmailService>();
////                        var dbContext = scope.ServiceProvider.GetRequiredService<GmailDbContext>();

////                        var userEmail = user.Key;
////                        var (_, _, accessToken) = user.Value;

////                        _logger.LogInformation($"⏳ Fetching emails for {userEmail}...");

////                        var emails = await gmailService.GetEmailsByLabelAsync(accessToken, "INBOX", 10);

////                        foreach (var emailDto in emails)
////                        {
////                            var emailEntity = new EmailEntity
////                            {
////                                UserEmail = userEmail,
////                                From = emailDto.From ?? "",
////                                Subject = emailDto.Subject ?? "",
////                                Message = emailDto.Message ?? "",
////                                FetchedAt = DateTime.UtcNow
////                            };

////                            foreach (var attachment in emailDto.Attachments)
////                            {
////                                if (string.IsNullOrEmpty(attachment.Base64Content)) continue;

////                                // Create folder per user
////                                var folderPath = Path.Combine("wwwroot", "GmailAttachments", userEmail);
////                                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

////                                var filePath = Path.Combine(folderPath, attachment.Name);
////                                var fileBytes = Convert.FromBase64String(attachment.Base64Content);
////                                await File.WriteAllBytesAsync(filePath, fileBytes, stoppingToken);

////                                emailEntity.Attachments.Add(new Models.AttachmentEntity
////                                {
////                                    Name = attachment.Name ?? "",
////                                    Size = attachment.Size,
////                                    Url = $"/GmailAttachments/{userEmail}/{attachment.Name}"
////                                });
////                            }

////                            dbContext.Emails.Add(emailEntity);
////                        }

////                        await dbContext.SaveChangesAsync(stoppingToken);

////                        _logger.LogInformation($"✅ {userEmail}: {emails.Count()} emails saved to DB with attachments.");
////                    }
////                }
////                catch (Exception ex)
////                {
////                    _logger.LogError($"❌ Background email fetch error: {ex.Message}");
////                }

////                await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
////            }
////        }
////    }
////}




//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using GIP.WebApi.Controllers;
//using GIP.Core.DataAccess;
//using GIP.Core.Models;
//using System;
//using System.IO;
//using System.Threading;
//using System.Threading.Tasks;

//namespace GIP.Core.Services.Gmail
//{
//    public class EmailFetchBackgroundService : BackgroundService
//    {
//        private readonly ILogger<EmailFetchBackgroundService> _logger;
//        private readonly IServiceScopeFactory _scopeFactory;

//        public EmailFetchBackgroundService(
//            ILogger<EmailFetchBackgroundService> logger,
//            IServiceScopeFactory scopeFactory)
//        {
//            _logger = logger;
//            _scopeFactory = scopeFactory;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    foreach (var user in GmailAuthController._credentialStore)
//                    {
//                        using var scope = _scopeFactory.CreateScope();

//                        var gmailService = scope.ServiceProvider.GetRequiredService<GmailEmailService>();
//                        var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();
//                        var configuration = scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

//                        var appBaseUrl = configuration["AppBaseUrl"]?.TrimEnd('/') ?? "";
//                        var userEmail = user.Key;
//                        var (_, _, accessToken) = user.Value;

//                        _logger.LogInformation($"⏳ Fetching emails for {userEmail}...");

//                        var emails = await gmailService.GetEmailsByLabelAsync(accessToken, "INBOX", 10);

//                        foreach (var emailDto in emails)
//                        {
//                            var emailEntity = new EmailEntity
//                            {
//                                UserEmail = userEmail,
//                                From = emailDto.From ?? "",
//                                Subject = emailDto.Subject ?? "",
//                                Message = emailDto.Message ?? "",
//                                FetchedAt = DateTime.UtcNow
//                            };

//                            // Sanitize email for folder name
//                            var safeUserEmail = userEmail.Replace("@", "_").Replace(".", "_");
//                            var folderPath = Path.Combine("wwwroot", "GmailAttachments", safeUserEmail);
//                            if (!Directory.Exists(folderPath))
//                                Directory.CreateDirectory(folderPath);

//                            foreach (var attachment in emailDto.Attachments)
//                            {
//                                if (string.IsNullOrEmpty(attachment.Base64Content)) continue;

//                                var filePath = Path.Combine(folderPath, attachment.Name);
//                                var fileBytes = Convert.FromBase64String(attachment.Base64Content);
//                                await File.WriteAllBytesAsync(filePath, fileBytes, stoppingToken);

//                                emailEntity.Attachments.Add(new AttachmentEntity
//                                {
//                                    Name = attachment.Name ?? "",
//                                    Size = attachment.Size,
//                                    Url = $"{appBaseUrl}/GmailAttachments/{safeUserEmail}/{attachment.Name}"
//                                });
//                            }

//                            dbContext.Emails.Add(emailEntity);
//                        }

//                        await dbContext.SaveChangesAsync(stoppingToken);

//                        _logger.LogInformation($"✅ {userEmail}: {emails.Count()} emails saved to DB with attachments.");
//                    }
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError($"❌ Background email fetch error: {ex.Message}");
//                }

//                await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
//            }
//        }
//    }
//}


