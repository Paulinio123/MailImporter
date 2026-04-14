using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Identity.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services.Hubs;
using GIP.Core.ViewModels.Dto.Request;
using GIP.Core.ViewModels.Dto.Response;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace GIP.Core.Services
{
    public class OutlookEmailService
    {
        private readonly HttpClient _httpClient;
        // Add these two
        private readonly IHubContext<OutlookEmailHub> _hubContext;
        private readonly IServiceScopeFactory _scopeFactory;

        private static readonly Dictionary<string, OutlookCredentialsRequest> _credentialsStore = new();

        public OutlookEmailService(
        HttpClient httpClient,
        IHubContext<OutlookEmailHub> hubContext,
        IServiceScopeFactory scopeFactory)
        {
            _httpClient = httpClient;
            _hubContext = hubContext;
            _scopeFactory = scopeFactory;
        }


        public void SetOutlookCredentials(OutlookCredentialsRequest request)
        {
            if (string.IsNullOrEmpty(request.UserEmail))
                throw new Exception("UserEmail cannot be empty.");

            _credentialsStore[request.UserEmail.ToLower()] = request;
            Console.WriteLine($"✅ Outlook credentials set for {request.UserEmail}");
        }
        public static IEnumerable<string> GetAllStoredUsers()
        {
            return _credentialsStore.Keys;
        }

        public OutlookCredentialsRequest GetCredentialsForUser(string userEmail)
        {
            var normalizedEmail = userEmail.ToLower();
            
            // First, try to get from in-memory cache
            if (_credentialsStore.TryGetValue(normalizedEmail, out var creds))
            {
                return creds;
            }

            // If not in memory, try to load from database
            Console.WriteLine($"🔍 Credentials not in memory for {userEmail}, checking database...");
            
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                
                var mailbox = db.MailBoxes
                    .FirstOrDefault(m => m.Email.ToLower() == normalizedEmail && m.Type == "outlook" && m.Status == "active");
                
                if (mailbox != null && !string.IsNullOrEmpty(mailbox.ClientId) && 
                    !string.IsNullOrEmpty(mailbox.ClientSecret) && !string.IsNullOrEmpty(mailbox.TenantId))
                {
                    var credentials = new OutlookCredentialsRequest
                    {
                        ClientId = mailbox.ClientId,
                        ClientSecret = mailbox.ClientSecret,
                        TenantId = mailbox.TenantId,
                        UserEmail = mailbox.Email,
                        UserId = mailbox.UserId
                    };
                    
                    // Store in memory cache for future requests
                    _credentialsStore[normalizedEmail] = credentials;
                    Console.WriteLine($"✅ Loaded credentials from database for {userEmail}");
                    
                    return credentials;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error loading credentials from database: {ex.Message}");
            }
            
            throw new Exception($"❌ Credentials not found for {userEmail} in memory or database. Please set credentials in Settings.");
        }

        public async System.Threading.Tasks.Task<string> GetAccessTokenAsync(OutlookCredentialsRequest creds)
        {
            var confidentialClient = ConfidentialClientApplicationBuilder
                .Create(creds.ClientId)
                .WithClientSecret(creds.ClientSecret)
                .WithAuthority(new Uri($"https://login.microsoftonline.com/{creds.TenantId}"))
                .Build();

            var result = await confidentialClient
                .AcquireTokenForClient(new[] { "https://graph.microsoft.com/.default" })
                .ExecuteAsync();

            return result.AccessToken;
        }

        // Fetch all folders including subfolders recursively
        public async Task<IEnumerable<MailFolderDto>> GetAllMailFoldersAsync(string userPrincipalName)
        {
            var creds = GetCredentialsForUser(userPrincipalName);
            var token = await GetAccessTokenAsync(creds);

            var allFolders = new List<MailFolderDto>();
            
            // Get top-level folders
            var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://graph.microsoft.com/v1.0/users/{userPrincipalName}/mailFolders?$select=id,displayName,totalItemCount,unreadItemCount&$top=500");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await SendWithRetryAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Graph API error: {response.StatusCode} - {content}");

            var folderResponse = JsonSerializer.Deserialize<MailFolderResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var topLevelFolders = folderResponse?.Value ?? new List<MailFolderDto>();
            allFolders.AddRange(topLevelFolders);
            
            // Recursively fetch child folders for each top-level folder
            foreach (var folder in topLevelFolders)
            {
                if (!string.IsNullOrEmpty(folder.Id))
                {
                    var childFolders = await GetChildFoldersRecursiveAsync(userPrincipalName, folder.Id, token, folder.DisplayName ?? "");
                    allFolders.AddRange(childFolders);
                }
            }
            
            Console.WriteLine($"📁 Total folders fetched (including subfolders): {allFolders.Count}");
            return allFolders;
        }
        
        // Helper method to recursively fetch child folders
        private async Task<List<MailFolderDto>> GetChildFoldersRecursiveAsync(string userPrincipalName, string parentFolderId, string token, string parentPath)
        {
            var childFolders = new List<MailFolderDto>();
            
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get,
                    $"https://graph.microsoft.com/v1.0/users/{userPrincipalName}/mailFolders/{parentFolderId}/childFolders?$select=id,displayName,totalItemCount,unreadItemCount&$top=500");

                request.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);
                
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"⚠️ Failed to fetch child folders for {parentFolderId}: {response.StatusCode}");
                    return childFolders;
                }
                
                var content = await response.Content.ReadAsStringAsync();
                var folderResponse = JsonSerializer.Deserialize<MailFolderResponse>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var children = folderResponse?.Value ?? new List<MailFolderDto>();
                
                foreach (var child in children)
                {
                    // Add visual hierarchy to display name for better UX
                    var displayName = $"{parentPath} > {child.DisplayName}";
                    child.DisplayName = displayName;
                    
                    childFolders.Add(child);
                    
                    // Recursively fetch grandchildren
                    if (!string.IsNullOrEmpty(child.Id))
                    {
                        var grandChildren = await GetChildFoldersRecursiveAsync(userPrincipalName, child.Id, token, displayName);
                        childFolders.AddRange(grandChildren);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error fetching child folders for {parentFolderId}: {ex.Message}");
            }
            
            return childFolders;
        }


        /// <summary>
        /// Background-safe: downloads attachment files from Graph, saves to disk, persists to DB,
        /// and triggers AI invoice processing. Called as fire-and-forget so the HTTP response
        /// returns immediately while heavy work continues on a thread-pool thread.
        /// </summary>
        private async System.Threading.Tasks.Task PersistOutlookEmailInBackgroundAsync(
            string token, string userPrincipalName, string messageId, EmailDto emailDto)
        {
            try
            {
                // Step 1 — download attachment content and save to disk
                using var helperScope = _scopeFactory.CreateScope();
                var attachmentHelper = helperScope.ServiceProvider.GetRequiredService<AttachmentHelper>();

                foreach (var att in emailDto.Attachments ?? new List<AttachmentDto>())
                {
                    if (att.Size > 0 && !string.IsNullOrEmpty(att.Id) && !string.IsNullOrEmpty(att.Name))
                    {
                        try
                        {
                            var base64 = await DownloadAttachmentValueAsync(token, userPrincipalName, messageId, att.Id);
                            if (!string.IsNullOrEmpty(base64))
                            {
                                att.FileUrl = await attachmentHelper.SaveAttachmentToFileAsync(userPrincipalName, att.Name, base64);
                                att.Base64Content = null;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Background: failed to download attachment '{att.Name}' for {messageId}: {ex.Message}");
                        }
                    }
                }

                // Step 2 — save email + attachments to DB and trigger AI invoice processing
                await SaveEmailToDbAsync(userPrincipalName, messageId, emailDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ PersistOutlookEmailInBackgroundAsync failed for {messageId}: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task SaveEmailToDbAsync(string userEmail, string messageId, EmailDto email)
        {
            Console.WriteLine($"💾 Saving email {messageId} for {userEmail}...");

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();

            // Check if email already exists
            var existingEmail = await db.OutlookEmails
                .Include(e => e.OutlookAttachments)
                .FirstOrDefaultAsync(e => e.MessageId == messageId);

            if (existingEmail != null)
            {
                Console.WriteLine($"⚠️ Email {messageId} already exists, checking for unprocessed invoices...");
                
                // ✅ Process invoices for existing email if not already processed
                await ProcessInvoicesForExistingOutlookEmailInService(existingEmail, userEmail, scope);
                return;
            }

            var entity = new OutlookEmailEntity
            {
                Subject = email.Subject ?? "",
                From = email.From ?? "",
                ReceivedDateTime = email.ReceivedAt ?? DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UserEmail = userEmail,
                MessageId = messageId,

                // ✅ Initialize attachments list
                OutlookAttachments = new List<OutlookAttachmentEntity>()
            };

            // ✅ Add attachments safely
            if (email.Attachments != null && email.Attachments.Any())
            {
                // Get AttachmentHelper if we need to save files
                var attachmentHelper = scope.ServiceProvider.GetRequiredService<AttachmentHelper>();
                
                foreach (var att in email.Attachments)
                {
                    string fileUrl = att.FileUrl ?? "";
                    
                    // If FileUrl is not set but Base64Content exists, save it to file
                    if (string.IsNullOrEmpty(fileUrl) && !string.IsNullOrEmpty(att.Base64Content) && !string.IsNullOrEmpty(att.Name))
                    {
                        try
                        {
                            fileUrl = await attachmentHelper.SaveAttachmentToFileAsync(userEmail, att.Name, att.Base64Content);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Failed to save attachment {att.Name} to file: {ex.Message}");
                        }
                    }
                    
                    entity.OutlookAttachments.Add(new OutlookAttachmentEntity
                    {
                        Name = att.Name ?? "",
                        ContentType = att.ContentType ?? "application/octet-stream",
                        Base64Content = "", // Don't store base64 in DB - use FileUrl instead
                        FileUrl = fileUrl,
                        Size = att.Size
                    });
                }
            }

            await db.OutlookEmails.AddAsync(entity);
            await db.SaveChangesAsync();

            Console.WriteLine($"✅ Email saved: {entity.Subject} ({messageId}) with {entity.OutlookAttachments.Count} attachments");

            // ✅ Process PDF attachments (single or merge when 2+ PDFs)
            if (entity.OutlookAttachments.Any(a => a.Name != null && a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
            {
                var savedEntity = await db.OutlookEmails
                    .Include(e => e.OutlookAttachments)
                    .FirstOrDefaultAsync(e => e.Id == entity.Id);

                if (savedEntity != null)
                {
                    var pdfTuples = new List<(int AttachmentId, string FilePath, string AttachmentName)>();
                    foreach (var attachment in savedEntity.OutlookAttachments.Where(a => a.Name != null && a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
                    {
                        if (string.IsNullOrEmpty(attachment.FileUrl)) continue;
                        var filePath = ResolveOutlookAttachmentPath(attachment.FileUrl);
                        if (filePath != null && System.IO.File.Exists(filePath))
                            pdfTuples.Add((attachment.Id, filePath, attachment.Name ?? ""));
                        else
                            Console.WriteLine($"   ⚠️ Attachment file not found: {attachment.Name}");
                    }
                    if (pdfTuples.Count > 0)
                    {
                        var emailSubject = savedEntity.Subject;
                        var senderEmail = savedEntity.From;
                        var messageIdForMove = savedEntity.MessageId;
                        var userEmailForMove = userEmail;
                        _ = System.Threading.Tasks.Task.Run(async () =>
                        {
                            try
                            {
                                using var invoiceScope = _scopeFactory.CreateScope();
                                var invoiceService = invoiceScope.ServiceProvider.GetRequiredService<InvoiceProcessingService>();
                                await invoiceService.ProcessEmailPdfAttachmentsAsync(savedEntity.Id, "outlook", emailSubject, senderEmail, pdfTuples);
                                var moveService = invoiceScope.ServiceProvider.GetService<IEmailMoveService>();
                                if (moveService != null)
                                    await moveService.MoveToProcessedFolderAsync("outlook", userEmailForMove, messageIdForMove, null);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Error processing invoice(s) for email {savedEntity.Id}: {ex.Message}");
                            }
                        });
                    }
                }
            }
        }

        private static string? ResolveOutlookAttachmentPath(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return null;
            if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var uri))
            {
                var urlPath = uri.AbsolutePath.TrimStart('/');
                var relativePath = urlPath.StartsWith("attachments/", StringComparison.OrdinalIgnoreCase) ? urlPath.Substring("attachments/".Length) : urlPath;
                var pathSegments = relativePath.Split('/');
                var decodedSegments = pathSegments.Select(segment => Uri.UnescapeDataString(segment)).ToArray();
                return Path.Combine(new[] { Directory.GetCurrentDirectory(), "Attachments" }.Concat(decodedSegments).ToArray());
            }
            var rel = fileUrl.TrimStart('/');
            if (rel.StartsWith("attachments/", StringComparison.OrdinalIgnoreCase)) rel = rel.Substring("attachments/".Length);
            var segs = rel.Split('/').Select(s => Uri.UnescapeDataString(s)).ToArray();
            return Path.Combine(new[] { Directory.GetCurrentDirectory(), "Attachments" }.Concat(segs).ToArray());
        }

        /// <summary>
        /// Process invoices for an existing Outlook email that may not have been processed before
        /// </summary>
        private async System.Threading.Tasks.Task ProcessInvoicesForExistingOutlookEmailInService(OutlookEmailEntity emailEntity, string userEmail, IServiceScope scope)
        {
            try
            {
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                var invoiceService = scope.ServiceProvider.GetService<InvoiceProcessingService>();
                
                if (invoiceService == null)
                {
                    Console.WriteLine("⚠️ InvoiceProcessingService not available");
                    return;
                }

                // Reload email with attachments to ensure they're loaded
                var emailWithAttachments = await db.OutlookEmails
                    .Include(e => e.OutlookAttachments)
                    .FirstOrDefaultAsync(e => e.Id == emailEntity.Id);

                if (emailWithAttachments == null)
                {
                    Console.WriteLine($"   ⚠️ Email {emailEntity.Id} not found in database");
                    return;
                }

                Console.WriteLine($"   📎 Email has {emailWithAttachments.OutlookAttachments?.Count ?? 0} total attachment(s)");

                // Check for PDF attachments
                var pdfAttachments = emailWithAttachments.OutlookAttachments?
                    .Where(a => a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (pdfAttachments == null || !pdfAttachments.Any())
                {
                    Console.WriteLine($"   ⚠️ No PDF attachments found for email {emailEntity.Id}");
                    if (emailWithAttachments.OutlookAttachments != null && emailWithAttachments.OutlookAttachments.Any())
                    {
                        Console.WriteLine($"   📋 Available attachments: {string.Join(", ", emailWithAttachments.OutlookAttachments.Select(a => a.Name))}");
                    }
                    return;
                }

                Console.WriteLine($"   Found {pdfAttachments.Count} PDF attachment(s), processing (merge when 2+ PDFs)...");
                var pdfTuples = new List<(int AttachmentId, string FilePath, string AttachmentName)>();
                foreach (var attachment in pdfAttachments)
                {
                    if (string.IsNullOrEmpty(attachment.FileUrl)) continue;
                    var filePath = ResolveOutlookAttachmentPath(attachment.FileUrl);
                    if (filePath != null && System.IO.File.Exists(filePath))
                        pdfTuples.Add((attachment.Id, filePath, attachment.Name ?? ""));
                    else
                        Console.WriteLine($"   ⚠️ Attachment file not found: {attachment.Name}");
                }
                if (pdfTuples.Count > 0)
                {
                    await invoiceService.ProcessEmailPdfAttachmentsAsync(emailWithAttachments.Id, "outlook", emailWithAttachments.Subject, emailWithAttachments.From, pdfTuples);
                    var moveService = scope.ServiceProvider.GetService<IEmailMoveService>();
                    if (moveService != null)
                        await moveService.MoveToProcessedFolderAsync("outlook", userEmail, emailWithAttachments.MessageId, null);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error processing invoices for existing Outlook email: {ex.Message}");
            }
        }

        // Fetch emails in a folder. When processForAi is false we only fetch/return,
        // and skip saving + AI processing (used for non-import folders).
        public async Task<IEnumerable<EmailDto>> GetEmailsByFolderAsync(
            string userPrincipalName,
            string folderId,
            int top = 10,
            bool processForAi = true)
        {
            var creds = GetCredentialsForUser(userPrincipalName);
            var token = await GetAccessTokenAsync(creds);

            var requestUrl =
                $"https://graph.microsoft.com/v1.0/users/{userPrincipalName}/mailFolders/{folderId}/messages?" +
                $"$top={top}&$select=id,subject,from,receivedDateTime,sentDateTime,bodyPreview,body&$expand=attachments($select=id,name,contentType,size,isInline)";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await SendWithRetryAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Graph API error: {response.StatusCode} - {content}");

            var emailResponse = JsonSerializer.Deserialize<EmailResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var emails = new List<EmailDto>();

            // ✅ Only fetch messages that contain at least one PDF or XML attachment
            var filteredMessages = (emailResponse?.Value ?? new List<EmailMessage>())
                .Where(m =>
                    m.Attachments != null && m.Attachments.Any(a =>
                        (!string.IsNullOrEmpty(a.Name) && (
                            a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                            a.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))) ||
                        (!string.IsNullOrEmpty(a.ContentType) && (
                            a.ContentType.Contains("pdf", StringComparison.OrdinalIgnoreCase) ||
                            a.ContentType.Contains("xml", StringComparison.OrdinalIgnoreCase)))
                    )
                )
                .ToList();


            foreach (var message in filteredMessages)
            {
                var emailDto = new EmailDto
                {
                    Id = message.Id,
                    Subject = message.Subject ?? "No Subject",
                    From = message.From?.EmailAddress?.Address,
                    Message = StripHtml(message.Body?.Content ?? "Attachment Only Email"),
                    ReceivedAt = message.ReceivedDateTime?.UtcDateTime,
                    SentAt = message.SentDateTime?.UtcDateTime,
                    Attachments = message.Attachments?.Select(att => new AttachmentDto
                    {
                        Id = att.Id,
                        Name = att.Name,
                        ContentType = att.ContentType,
                        Size = att.Size,
                        Base64Content = null,
                        IsInline = att.IsInline
                    }).ToList() ?? new List<AttachmentDto>()
                };

            // ✅ Filter: only keep emails that have PDF/XML attachments
            var pdfXmlAttachments = emailDto.Attachments.Where(att =>
                !string.IsNullOrEmpty(att.Name) &&
                (att.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                 att.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            ).ToList();

            if (!pdfXmlAttachments.Any())
            {
                Console.WriteLine($"⛔ Skipping email with no PDF/XML attachments: {emailDto.Subject}");
                continue;
            }

                // ✅ Invoice detection (fast, CPU-only — no network/DB)
                using (var detectionScope = _scopeFactory.CreateScope())
                {
                    var detectionService = detectionScope.ServiceProvider.GetService<InvoiceDetectionService>();
                    if (detectionService != null)
                    {
                        bool isLikelyInvoice = pdfXmlAttachments.Any(att =>
                            detectionService.IsLikelyInvoice(emailDto.Subject, emailDto.From, att.Name));

                        if (!isLikelyInvoice)
                        {
                            Console.WriteLine($"⛔ Skipping non-invoice email: {emailDto.Subject}");
                            continue;
                        }

                        Console.WriteLine($"✅ Invoice email detected: {emailDto.Subject}");
                    }
                }

                // ✅ Return email metadata to frontend immediately (FileUrl will be populated in background)
                emails.Add(emailDto);

                // ✅ Fire-and-forget: download attachments → save to disk → save to DB → run AI
                if (processForAi)
                {
                    var capturedToken = token;
                    var capturedUser  = userPrincipalName;
                    var capturedMsgId = message.Id!;
                    var capturedDto   = emailDto;
                    _ = System.Threading.Tasks.Task.Run(async () =>
                    {
                        try   { await PersistOutlookEmailInBackgroundAsync(capturedToken, capturedUser, capturedMsgId, capturedDto); }
                        catch (Exception bgEx) { Console.WriteLine($"❌ Background Outlook persist failed for {capturedMsgId}: {bgEx.Message}"); }
                    });
                }
            }

            return emails;
        }


       
        // ✅ NEW: Fetch single email by messageId
        public async Task<EmailDto?> GetEmailByIdAsync(string userPrincipalName, string messageId)
        {
            var creds = GetCredentialsForUser(userPrincipalName);
            var token = await GetAccessTokenAsync(creds);

            var requestUrl =
                $"https://graph.microsoft.com/v1.0/users/{userPrincipalName}/messages/{messageId}?$expand=attachments($select=id,name,contentType,size,isInline)";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await SendWithRetryAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Graph API error: {response.StatusCode} - {content}");

            var message = JsonSerializer.Deserialize<EmailMessage>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (message == null) return null;

            var emailDto = new EmailDto
            {
                Id = message.Id,
                Subject = message.Subject ?? "No Subject",
                From = message.From?.EmailAddress?.Address,
                Message = StripHtml(message.Body?.Content ?? "Attachment Only Email"),
                ReceivedAt = message.ReceivedDateTime?.UtcDateTime,
                SentAt = message.SentDateTime?.UtcDateTime,
                Attachments = message.Attachments?.Select(att => new AttachmentDto
                {
                    Id = att.Id,
                    Name = att.Name,
                    ContentType = att.ContentType,
                    Size = att.Size,
                    Base64Content = null,
                    IsInline = att.IsInline
                }).ToList() ?? new List<AttachmentDto>()
            };

            // Get AttachmentHelper to save files
            using var helperScope = _scopeFactory.CreateScope();
            var attachmentHelper = helperScope.ServiceProvider.GetRequiredService<AttachmentHelper>();

            foreach (var att in emailDto.Attachments)
            {
                if (att.Size > 0)
                {
                    try
                    {
                        // Download attachment as base64
                        var base64 = await DownloadAttachmentValueAsync(token, userPrincipalName, message.Id!, att.Id!);
                        
                        // Save to file system and get URL
                        if (!string.IsNullOrEmpty(base64) && !string.IsNullOrEmpty(att.Name))
                        {
                            var fileUrl = await attachmentHelper.SaveAttachmentToFileAsync(userPrincipalName, att.Name, base64);
                            att.FileUrl = fileUrl;
                            // Clear base64 content - don't expose it to client
                            att.Base64Content = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Failed to download/save attachment {att.Id} for {message.Id}: {ex.Message}");
                        att.Base64Content = null;
                        att.FileUrl = null;
                    }
                }
            }

            return emailDto;
        }
        /// <summary>
        /// Gets the parent folder id of a message (to check if message is in the selected import folder before moving).
        /// </summary>
        public async Task<string?> GetMessageParentFolderIdAsync(string userPrincipalName, string messageId)
        {
            var creds = GetCredentialsForUser(userPrincipalName);
            if (creds == null) return null;
            var token = await GetAccessTokenAsync(creds);
            if (string.IsNullOrEmpty(token)) return null;
            var requestUrl = $"https://graph.microsoft.com/v1.0/users/{Uri.EscapeDataString(userPrincipalName)}/messages/{Uri.EscapeDataString(messageId)}?$select=parentFolderId";
            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            var response = await SendWithRetryAsync(request);
            if (!response.IsSuccessStatusCode) return null;
            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            return doc.RootElement.TryGetProperty("parentFolderId", out var p) ? p.GetString() : null;
        }

        // ✅ YEH NAYA METHOD ADD KAREIN existing class ke andar
        public bool ValidateClientState(string receivedClientState, string expectedUserEmail)
        {
            return string.Equals(receivedClientState, expectedUserEmail, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Get attachment file for download (used by OutlookController).
        /// Returns (content, contentType, fileName) or null if not found/unauthorized.
        /// </summary>
        public async Task<(byte[] content, string contentType, string fileName)?> GetAttachmentAsync(string userEmail, string messageId, string attachmentId)
        {
            var creds = GetCredentialsForUser(userEmail);
            if (creds == null) return null;
            var token = await GetAccessTokenAsync(creds);
            if (string.IsNullOrEmpty(token)) return null;

            var userPrincipalName = userEmail.Trim();
            try
            {
                // Get metadata (name, contentType) from Graph
                var metaReq = new HttpRequestMessage(HttpMethod.Get,
                    $"https://graph.microsoft.com/v1.0/users/{Uri.EscapeDataString(userPrincipalName)}/messages/{Uri.EscapeDataString(messageId)}/attachments/{attachmentId}");
                metaReq.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var metaRes = await SendWithRetryAsync(metaReq);
                if (!metaRes.IsSuccessStatusCode) return null;

                var metaJson = await metaRes.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(metaJson);
                var root = doc.RootElement;
                var name = root.TryGetProperty("name", out var n) ? n.GetString() ?? "attachment" : "attachment";
                var contentType = root.TryGetProperty("contentType", out var c) ? c.GetString() ?? "application/octet-stream" : "application/octet-stream";

                var base64 = await DownloadAttachmentValueAsync(token, userPrincipalName, messageId, attachmentId);
                if (string.IsNullOrEmpty(base64)) return null;
                var content = Convert.FromBase64String(base64);
                return (content, contentType, name);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ GetAttachmentAsync failed: {ex.Message}");
                return null;
            }
        }

        private async Task<string?> DownloadAttachmentValueAsync(string token, string userPrincipalName, string messageId, string attachmentId)
        {
            var attReq = new HttpRequestMessage(HttpMethod.Get,
                $"https://graph.microsoft.com/v1.0/users/{userPrincipalName}/messages/{messageId}/attachments/{attachmentId}/$value");

            attReq.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var attRes = await SendWithRetryAsync(attReq);
            if (!attRes.IsSuccessStatusCode)
                throw new Exception($"Attachment download failed: {attRes.StatusCode}");

            var fileBytes = await attRes.Content.ReadAsByteArrayAsync();
            return Convert.ToBase64String(fileBytes);
        }

        // Helper method to retry HTTP requests on transient failures
        private async Task<HttpResponseMessage> SendWithRetryAsync(HttpRequestMessage request, int maxRetries = 3)
        {
            int attempt = 0;
            Exception? lastException = null;
            HttpRequestMessage? currentRequest = request;

            while (attempt < maxRetries)
            {
                try
                {
                    // Clone request for retries (HttpRequestMessage can only be sent once)
                    if (attempt > 0)
                    {
                        currentRequest = new HttpRequestMessage(request.Method, request.RequestUri);
                        foreach (var header in request.Headers)
                        {
                            currentRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);
                        }
                        // Note: Content cannot be cloned easily, so we only retry GET requests or requests without content
                        // For POST/PUT with content, we'll need to recreate the content from the original request
                        if (request.Content != null && attempt == 1)
                        {
                            // For first retry, try to reuse content if possible
                            // This is a limitation - for complex retries with content, consider storing content separately
                            currentRequest.Content = request.Content;
                        }
                    }

                    var response = await _httpClient.SendAsync(currentRequest ?? request);
                    
                    // If successful or non-retryable error, return immediately
                    if (response.IsSuccessStatusCode || 
                        (int)response.StatusCode >= 400 && (int)response.StatusCode < 500)
                    {
                        return response;
                    }

                    // For 5xx errors, retry
                    if ((int)response.StatusCode >= 500)
                    {
                        Console.WriteLine($"⚠️ Server error {response.StatusCode}, retrying... (Attempt {attempt + 1}/{maxRetries})");
                        await System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), CancellationToken.None); // Exponential backoff
                        attempt++;
                        continue;
                    }

                    return response;
                }
                catch (System.Net.Http.HttpRequestException ex) when (
                    ex.InnerException is System.Net.Sockets.SocketException ||
                    ex.Message.Contains("forcibly closed") ||
                    ex.Message.Contains("connection") ||
                    ex.Message.Contains("timeout"))
                {
                    lastException = ex;
                    attempt++;
                    Console.WriteLine($"⚠️ Connection error: {ex.Message}, retrying... (Attempt {attempt}/{maxRetries})");
                    
                    if (attempt < maxRetries)
                    {
                        await System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), CancellationToken.None); // Exponential backoff: 2s, 4s, 8s
                    }
                }
                catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
                {
                    lastException = ex;
                    attempt++;
                    Console.WriteLine($"⚠️ Timeout error, retrying... (Attempt {attempt}/{maxRetries})");
                    
                    if (attempt < maxRetries)
                    {
                        await System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), CancellationToken.None);
                    }
                }
            }

            // All retries exhausted
            throw new Exception($"Failed to send HTTP request after {maxRetries} attempts. Last error: {lastException?.Message}", lastException);
        }

        /// <summary>
        /// Move a message to another folder (e.g. processed/export). Uses Graph API POST /users/{id}/messages/{id}/move.
        /// </summary>
        public async Task<bool> MoveMessageToFolderAsync(string userPrincipalName, string messageId, string destinationFolderId)
        {
            if (string.IsNullOrEmpty(messageId) || string.IsNullOrEmpty(destinationFolderId))
                return false;
            var creds = GetCredentialsForUser(userPrincipalName);
            if (creds == null) return false;
            var token = await GetAccessTokenAsync(creds);
            if (string.IsNullOrEmpty(token)) return false;

            var url = $"https://graph.microsoft.com/v1.0/users/{Uri.EscapeDataString(userPrincipalName)}/messages/{Uri.EscapeDataString(messageId)}/move";
            var body = new { destinationId = destinationFolderId };
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            request.Content = new StringContent(JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json");

            var response = await SendWithRetryAsync(request);
            return response.IsSuccessStatusCode;
        }

        public static string StripHtml(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;
            html = System.Text.RegularExpressions.Regex.Replace(html, "<style.*?>.*?</style>", "", System.Text.RegularExpressions.RegexOptions.Singleline);
            html = System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", "");
            return html.Replace("&nbsp;", " ").Trim();
        }
    }






}
