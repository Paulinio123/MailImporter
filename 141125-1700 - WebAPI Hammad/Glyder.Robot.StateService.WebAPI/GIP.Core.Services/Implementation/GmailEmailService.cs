#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.ViewModels.Dto.Response;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;

namespace GIP.Core.Services.Gmail
{
    public class GmailEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider _serviceProvider;

        public GmailEmailService(IConfiguration configuration, IServiceProvider serviceProvider)
        {
            _configuration = configuration;
            _serviceProvider = serviceProvider;
        }

        /// <param name="processForAi">When false, only fetch and return emails (no save, no invoice processing). Use when the label is not the user's import folder.</param>
        public async Task<(IEnumerable<EmailDto> Emails, string? NextPageToken)> GetEmailsByLabelAsync(
            string accessToken,
            string labelId,
            string userEmail,
            int page = 1,
            int pageSize = 20,
            string? pageToken = null,
            bool processForAi = true)
        {
            var credential = GoogleCredential.FromAccessToken(accessToken);
            var service = new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Scansys Gmail Integration"
            });

            var emails = new List<EmailDto>();

            var listRequest = service.Users.Messages.List("me");
            listRequest.LabelIds = new[] { labelId };
            listRequest.MaxResults = pageSize;

            // 🔥 KEY OPTIMIZATION: Filter at Gmail API level
            listRequest.Q = "has:attachment (filename:pdf OR filename:xml)";

            // Use provided pageToken directly (more efficient than resolving from page number)
            // If no pageToken provided and page > 1, fallback to resolving (for backwards compatibility)
            if (!string.IsNullOrEmpty(pageToken))
            {
                listRequest.PageToken = pageToken;
            }
            else if (page > 1)
            {
                // Fallback: resolve page token if not provided (less efficient)
                pageToken = await ResolvePageToken(service, labelId, page, pageSize);
                if (!string.IsNullOrEmpty(pageToken))
                    listRequest.PageToken = pageToken;
            }

            var listResponse = await listRequest.ExecuteAsync();
            Console.WriteLine($"📨 Gmail returned {listResponse.Messages?.Count ?? 0} messages with PDF/XML attachments");

            if (listResponse.Messages == null || listResponse.Messages.Count == 0)
                return (Enumerable.Empty<EmailDto>(), null);

            // Fetch message details in parallel for better performance
            var fetchTasks = listResponse.Messages.Select(async msg =>
            {
                var fullMsgReq = service.Users.Messages.Get("me", msg.Id);
                fullMsgReq.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Full;
                return await fullMsgReq.ExecuteAsync();
            });

            var fullMessages = await System.Threading.Tasks.Task.WhenAll(fetchTasks);

            // Process each message
            foreach (var fullMsg in fullMessages)
            {
                var receivedAt = fullMsg.InternalDate.HasValue
                    ? DateTimeOffset.FromUnixTimeMilliseconds(fullMsg.InternalDate.Value).UtcDateTime
                    : (DateTime?)null;
                var dto = new EmailDto
                {
                    Id = fullMsg.Id,
                    Subject = fullMsg.Payload.Headers.FirstOrDefault(h => h.Name == "Subject")?.Value,
                    From = fullMsg.Payload.Headers.FirstOrDefault(h => h.Name == "From")?.Value,
                    Message = StripHtml(GetBody(fullMsg.Payload)),
                    ReceivedAt = receivedAt,
                    Attachments = new List<AttachmentDto>()
                };

                var downloadTasks = new List<Task<(MessagePart part, MessagePartBody body)>>();
                await ExtractAttachmentsAsync(dto, fullMsg.Payload, service, fullMsg.Id, downloadTasks);

                // Download all attachments in parallel
                var results = await System.Threading.Tasks.Task.WhenAll(downloadTasks);

                foreach (var item in results)
                {
                    dto.Attachments.Add(new AttachmentDto
                    {
                        Id = item.part.Body.AttachmentId,
                        Name = item.part.Filename,
                        Size = item.part.Body.Size ?? 0,
                        Base64Content = FixBase64String(item.body.Data)
                    });
                }

                // ✅ Filter: Only process emails with PDF/XML attachments that are invoices
                var pdfXmlAttachments = dto.Attachments.Where(att => 
                    !string.IsNullOrEmpty(att.Name) && 
                    (att.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || 
                     att.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                ).ToList();

                if (!pdfXmlAttachments.Any())
                {
                    Console.WriteLine($"⛔ Skipping email with no PDF/XML attachments: {dto.Subject}");
                    continue; // Skip - no PDF/XML attachments
                }

                // ✅ Check if email is likely an invoice BEFORE saving/returning
                using (var detectionScope = _serviceProvider.CreateScope())
                {
                    var detectionService = detectionScope.ServiceProvider.GetService<InvoiceDetectionService>();
                    if (detectionService != null)
                    {
                        // Check if any PDF/XML attachment suggests it's an invoice
                        bool isLikelyInvoice = pdfXmlAttachments.Any(att => 
                            detectionService.IsLikelyInvoice(
                                dto.Subject, 
                                dto.From, 
                                att.Name
                            ));

                        if (!isLikelyInvoice)
                        {
                            Console.WriteLine($"⛔ Skipping non-invoice email: {dto.Subject}");
                            continue; // Skip this email - don't save or return it
                        }

                        Console.WriteLine($"✅ Invoice email detected: {dto.Subject}");
                    }
                }

                // ✅ Add to response immediately; DB save + AI runs in background (import folder only)
                emails.Add(dto);

                if (processForAi)
                {
                    var capturedDto   = dto;
                    var capturedEmail = userEmail;
                    _ = System.Threading.Tasks.Task.Run(async () =>
                    {
                        try   { await SaveEmailToDatabase(capturedEmail, capturedDto); }
                        catch (Exception bgEx) { Console.WriteLine($"❌ Background Gmail save/AI failed: {bgEx.Message}"); }
                    });
                }
            }

            Console.WriteLine($"✅ Processed {emails.Count} emails with PDF/XML attachments");
            return (emails, listResponse.NextPageToken);
        }

        private async System.Threading.Tasks.Task SaveEmailToDatabase(string userEmail, EmailDto emailDto)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();

                // Check if email already exists
                var existingEmail = await db.Emails
                    .Include(e => e.Attachments)
                    .FirstOrDefaultAsync(e => e.GmailMessageId == emailDto.Id);

                if (existingEmail != null)
                {
                    Console.WriteLine($"⚠️ Email {emailDto.Id} already exists, checking for unprocessed invoices...");
                    
                    // ✅ Process invoices for existing email if not already processed
                    await ProcessInvoicesForExistingEmail(existingEmail, userEmail, scope);
                    return;
                }

                // Create email entity (we don't need to store full mail body)
                var emailEntity = new EmailEntity
                {
                    GmailMessageId = emailDto.Id ?? "",
                    UserEmail = userEmail,
                    From = emailDto.From ?? "",
                    Subject = emailDto.Subject ?? "",
                    Message = emailDto.Message ?? "",
                    ReceivedDateTime = emailDto.ReceivedAt ?? DateTime.UtcNow,
                    FetchedAt = DateTime.UtcNow,
                    Attachments = new List<AttachmentEntity>()
                };

                // Add attachments
                if (emailDto.Attachments != null && emailDto.Attachments.Any())
                {
                    foreach (var att in emailDto.Attachments)
                    {
                        // Save attachment file to disk (similar to Outlook)
                        var attachmentUrl = await SaveAttachmentToFileSystem(userEmail, att);

                        emailEntity.Attachments.Add(new AttachmentEntity
                        {
                            Name = att.Name ?? "unnamed",
                            Url = attachmentUrl,
                            Size = att.Size
                        });
                    }
                }

                await db.Emails.AddAsync(emailEntity);
                await db.SaveChangesAsync();

                Console.WriteLine($"✅ Gmail email saved to database: {emailEntity.Subject} with {emailEntity.Attachments.Count} attachments");

                // ✅ Process PDF attachments (single or multiple with merge when 2+ PDFs)
                var pdfList = emailEntity.Attachments?.Where(a => a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)).ToList();
                if (pdfList != null && pdfList.Any())
                {
                    var sanitizedEmail = userEmail.Replace("@", "_").Replace(".", "_");
                    var pdfTuples = new List<(int AttachmentId, string FilePath, string AttachmentName)>();
                    foreach (var attachment in pdfList)
                    {
                        var urlPath = attachment.Url?.Replace($"/GmailAttachments/" + sanitizedEmail + "/", "") ?? "";
                        var fileName = Uri.UnescapeDataString(urlPath);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments", sanitizedEmail, fileName);
                        if (!System.IO.File.Exists(filePath))
                        {
                            var directory = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments", sanitizedEmail);
                            if (Directory.Exists(directory))
                            {
                                var matchingFile = Directory.GetFiles(directory).FirstOrDefault(f =>
                                    Path.GetFileName(f).Equals(fileName, StringComparison.OrdinalIgnoreCase) ||
                                    Path.GetFileName(f).EndsWith($"_{attachment.Name}", StringComparison.OrdinalIgnoreCase));
                                if (matchingFile != null) filePath = matchingFile;
                            }
                        }
                        if (System.IO.File.Exists(filePath))
                            pdfTuples.Add((attachment.Id, filePath, attachment.Name));
                        else
                            Console.WriteLine($"⚠️ Attachment file not found: {attachment.Name}");
                    }
                    if (pdfTuples.Count > 0)
                    {
                        var emailSubject = emailEntity.Subject;
                        var senderEmail = emailEntity.From;
                        var gmailMessageId = emailEntity.GmailMessageId;
                        _ = System.Threading.Tasks.Task.Run(async () =>
                        {
                            try
                            {
                                using var invoiceScope = _serviceProvider.CreateScope();
                                var invoiceService = invoiceScope.ServiceProvider.GetRequiredService<InvoiceProcessingService>();
                                await invoiceService.ProcessEmailPdfAttachmentsAsync(emailEntity.Id, "gmail", emailSubject, senderEmail, pdfTuples);
                                var moveService = invoiceScope.ServiceProvider.GetService<IEmailMoveService>();
                                if (moveService != null)
                                    await moveService.MoveToProcessedFolderAsync("gmail", userEmail, gmailMessageId, null);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Error processing invoice(s) for email {emailEntity.Id}: {ex.Message}");
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving Gmail email to database: {ex.Message}");
            }
        }

        /// <summary>
        /// Process invoices for an existing email that may not have been processed before
        /// </summary>
        private async System.Threading.Tasks.Task ProcessInvoicesForExistingEmail(EmailEntity emailEntity, string userEmail, IServiceScope scope)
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

                // Check for PDF attachments
                var pdfAttachments = emailEntity.Attachments?
                    .Where(a => a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (pdfAttachments == null || !pdfAttachments.Any())
                {
                    Console.WriteLine($"   No PDF attachments found for email {emailEntity.Id}");
                    return;
                }

                Console.WriteLine($"   Found {pdfAttachments.Count} PDF attachment(s), processing (merge when 2+ PDFs)...");
                var sanitizedEmail = userEmail.Replace("@", "_").Replace(".", "_");
                var pdfTuples = new List<(int AttachmentId, string FilePath, string AttachmentName)>();
                foreach (var attachment in pdfAttachments)
                {
                    var urlPath = attachment.Url?.Replace($"/GmailAttachments/" + sanitizedEmail + "/", "") ?? "";
                    var fileName = Uri.UnescapeDataString(urlPath);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments", sanitizedEmail, fileName);
                    if (!System.IO.File.Exists(filePath))
                    {
                        var directory = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments", sanitizedEmail);
                        if (Directory.Exists(directory))
                        {
                            var matchingFile = Directory.GetFiles(directory).FirstOrDefault(f =>
                                Path.GetFileName(f).Equals(fileName, StringComparison.OrdinalIgnoreCase) ||
                                Path.GetFileName(f).EndsWith($"_{attachment.Name}", StringComparison.OrdinalIgnoreCase));
                            if (matchingFile != null) filePath = matchingFile;
                        }
                    }
                    if (System.IO.File.Exists(filePath))
                        pdfTuples.Add((attachment.Id, filePath, attachment.Name));
                    else
                        Console.WriteLine($"   ⚠️ Attachment file not found: {attachment.Name}");
                }
                if (pdfTuples.Count > 0)
                {
                    await invoiceService.ProcessEmailPdfAttachmentsAsync(emailEntity.Id, "gmail", emailEntity.Subject, emailEntity.From, pdfTuples);
                    var moveService = scope.ServiceProvider.GetService<IEmailMoveService>();
                    if (moveService != null)
                        await moveService.MoveToProcessedFolderAsync("gmail", userEmail, emailEntity.GmailMessageId, null);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error processing invoices for existing email: {ex.Message}");
            }
        }

        private async Task<string> SaveAttachmentToFileSystem(string userEmail, AttachmentDto attachment)
        {
            try
            {
                // Create directory for user's Gmail attachments
                var baseDir = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments");
                var sanitizedEmail = userEmail.Replace("@", "_").Replace(".", "_");
                var userDir = Path.Combine(baseDir, sanitizedEmail);

                if (!Directory.Exists(userDir))
                    Directory.CreateDirectory(userDir);

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}_{attachment.Name}";
                var filePath = Path.Combine(userDir, fileName);

                // Save base64 content to file
                if (!string.IsNullOrEmpty(attachment.Base64Content))
                {
                    var fileBytes = Convert.FromBase64String(attachment.Base64Content);
                    await File.WriteAllBytesAsync(filePath, fileBytes);
                }

                // Return URL path
                return $"/GmailAttachments/{sanitizedEmail}/{fileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving Gmail attachment to file system: {ex.Message}");
                return "";
            }
        }

        private static async System.Threading.Tasks.Task ExtractAttachmentsAsync(
            EmailDto dto,
            MessagePart part,
            GmailService service,
            string messageId,
            List<Task<(MessagePart part, MessagePartBody body)>> downloadTasks)
        {
            if (part == null) return;

            var hasAttachmentId = !string.IsNullOrEmpty(part.Body?.AttachmentId);
            var isPdfOrXml =
                !string.IsNullOrEmpty(part.Filename) &&
                (part.Filename.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                 part.Filename.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));

            if (hasAttachmentId && isPdfOrXml)
            {
                downloadTasks.Add(System.Threading.Tasks.Task.Run(async () =>
                {
                    var body = await service.Users.Messages.Attachments
                        .Get("me", messageId, part.Body.AttachmentId)
                        .ExecuteAsync();
                    return (part, body);
                }));
                return;
            }

            if (part.Parts != null)
            {
                foreach (var p in part.Parts)
                    await ExtractAttachmentsAsync(dto, p, service, messageId, downloadTasks);
            }
        }

        public async Task<IList<Label>> GetAllLabelsAsync(string accessToken, string userEmail)
        {
            var credential = GoogleCredential.FromAccessToken(accessToken);
            var service = new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Scansys Gmail Integration"
            });

            var request = service.Users.Labels.List("me");
            var response = await request.ExecuteAsync();
            var labels = response.Labels ?? new List<Label>();

            // Save labels to database
            await SaveLabelsToDatabase(userEmail, labels);

            return labels;
        }

        /// <summary>
        /// Add a label to a message (e.g. move to "Processed" folder). Uses Gmail API users.messages.modify.
        /// </summary>
        public async Task<bool> AddLabelToMessageAsync(string accessToken, string messageId, string labelId)
        {
            return await AddAndRemoveLabelsAsync(accessToken, messageId, addLabelIds: new[] { labelId }, removeLabelIds: null);
        }

        /// <summary>
        /// Add archive label and remove import label so the message moves from import to archive (no longer shows in import folder).
        /// </summary>
        public async Task<bool> AddAndRemoveLabelsAsync(string accessToken, string messageId, IList<string>? addLabelIds, IList<string>? removeLabelIds)
        {
            if (string.IsNullOrEmpty(messageId))
                return false;
            if ((addLabelIds == null || addLabelIds.Count == 0) && (removeLabelIds == null || removeLabelIds.Count == 0))
                return true;
            var credential = GoogleCredential.FromAccessToken(accessToken);
            var service = new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Scansys Gmail Integration"
            });
            var modify = new ModifyMessageRequest
            {
                AddLabelIds = addLabelIds?.ToList() ?? new List<string>(),
                RemoveLabelIds = removeLabelIds?.ToList() ?? new List<string>()
            };
            try
            {
                await service.Users.Messages.Modify(modify, "me", messageId).ExecuteAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gmail modify labels failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get a message's label IDs (to check if message is in the selected import folder before adding processed label).
        /// </summary>
        public async Task<IList<string>?> GetMessageLabelIdsAsync(string accessToken, string messageId)
        {
            if (string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(messageId))
                return null;
            var credential = GoogleCredential.FromAccessToken(accessToken);
            var service = new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Scansys Gmail Integration"
            });
            try
            {
                var message = await service.Users.Messages.Get("me", messageId).ExecuteAsync();
                return message.LabelIds ?? new List<string>();
            }
            catch
            {
                return null;
            }
        }

        private async System.Threading.Tasks.Task SaveLabelsToDatabase(string userEmail, IList<Label> labels)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();

                // Find mailbox record for this user
                var mailbox = await db.MailBoxes
                    .FirstOrDefaultAsync(m => m.Email.ToLower() == userEmail.ToLower() && m.Type == "gmail");

                if (mailbox != null)
                {
                    // Convert labels to a simplified format for storage
                    var folderList = labels.Select(l => new
                    {
                        id = l.Id,
                        name = l.Name,
                        type = l.Type,
                        messagesTotal = l.MessagesTotal ?? 0,
                        messagesUnread = l.MessagesUnread ?? 0
                    }).ToList();

                    // Serialize folders to JSON
                    mailbox.Folders = JsonSerializer.Serialize(folderList);
                    mailbox.UpdatedAt = DateTime.UtcNow;
                    db.MailBoxes.Update(mailbox);
                    await db.SaveChangesAsync();

                    Console.WriteLine($"📦 Saved {labels.Count} Gmail labels/folders for {userEmail}");
                }
                else
                {
                    Console.WriteLine($"⚠️ Mailbox not found for {userEmail}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving Gmail labels to database: {ex.Message}");
            }
        }

        private async Task<string?> ResolvePageToken(GmailService service, string labelId, int page, int pageSize)
        {
            if (page <= 1)
                return null;

            string? pageToken = null;

            // Navigate to the correct page
            for (int i = 1; i < page; i++)
            {
                var request = service.Users.Messages.List("me");
                request.LabelIds = new List<string> { labelId };
                request.MaxResults = pageSize;
                request.Q = "has:attachment (filename:pdf OR filename:xml)";

                if (!string.IsNullOrEmpty(pageToken))
                    request.PageToken = pageToken;

                var response = await request.ExecuteAsync();
                pageToken = response.NextPageToken;

                if (string.IsNullOrEmpty(pageToken))
                    break;
            }

            return pageToken;
        }

        private static string FixBase64String(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            string fixedBase64 = input.Replace('-', '+').Replace('_', '/');
            switch (fixedBase64.Length % 4)
            {
                case 2: fixedBase64 += "=="; break;
                case 3: fixedBase64 += "="; break;
            }
            return fixedBase64;
        }

        private static string GetBody(MessagePart payload)
        {
            if (payload.Body != null && !string.IsNullOrEmpty(payload.Body.Data))
                return Base64UrlDecode(payload.Body.Data);

            if (payload.Parts != null)
            {
                foreach (var part in payload.Parts)
                {
                    var text = GetBody(part);
                    if (!string.IsNullOrEmpty(text)) return text;
                }
            }
            return string.Empty;
        }

        private static string Base64UrlDecode(string input)
        {
            string s = input.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4)
            {
                case 2: s += "=="; break;
                case 3: s += "="; break;
            }
            return Encoding.UTF8.GetString(Convert.FromBase64String(s));
        }

        private static string StripHtml(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;
            html = Regex.Replace(html, "<(script|style)[^>]*>.*?</\\1>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            html = Regex.Replace(html, "<.*?>", string.Empty, RegexOptions.Singleline);
            html = html.Replace("&nbsp;", " ").Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">").Trim();
            html = Regex.Replace(html, @"\s{2,}", " ").Trim();
            return html;
        }

    }
}


//using Google.Apis.Auth.OAuth2;
//using Google.Apis.Gmail.v1;
//using Google.Apis.Gmail.v1.Data;
//using Google.Apis.Services;
//using Microsoft.Extensions.Configuration;
//using System.Text;
//using System.Text.RegularExpressions;

//namespace GIP.Core.Services.Gmail
//{
//    public class GmailEmailService
//    {
//        private readonly IConfiguration _configuration;

//        public GmailEmailService(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        // ✅ Fetch emails by label (dynamic, attachments included)
//        public async Task<IEnumerable<EmailDto>> GetEmailsByLabelAsync(string accessToken, string labelId, int top = 10)
//        {
//            if (string.IsNullOrEmpty(labelId))
//                labelId = "INBOX"; // fallback

//            try
//            {
//                var credential = GoogleCredential.FromAccessToken(accessToken);

//                var service = new GmailService(new BaseClientService.Initializer
//                {
//                    HttpClientInitializer = credential,
//                    ApplicationName = "Scansys Gmail Integration"
//                });

//                var request = service.Users.Messages.List("me");
//                request.LabelIds = new List<string> { labelId };
//                request.MaxResults = top;

//                var response = await request.ExecuteAsync();
//                var emails = new List<EmailDto>();
//                if (response.Messages == null || response.Messages.Count == 0)
//                    return emails;

//                foreach (var msg in response.Messages)
//                {
//                    var emailReq = service.Users.Messages.Get("me", msg.Id);
//                    emailReq.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Full;
//                    var email = await emailReq.ExecuteAsync();

//                    var subject = email.Payload.Headers.FirstOrDefault(h => h.Name == "Subject")?.Value;
//                    var from = email.Payload.Headers.FirstOrDefault(h => h.Name == "From")?.Value;
//                    var body = GetBody(email.Payload);

//                    var emailDto = new EmailDto
//                    {
//                        Subject = subject,
//                        From = from,
//                        Message = StripHtml(body),
//                        Attachments = new List<AttachmentDto>()
//                    };

//                    if (email.Payload.Parts != null)
//                    {
//                        foreach (var part in email.Payload.Parts)
//                        {
//                            if (!string.IsNullOrEmpty(part.Filename) && part.Body?.AttachmentId != null)
//                            {
//                                var attach = await service.Users.Messages.Attachments
//                                    .Get("me", email.Id, part.Body.AttachmentId)
//                                    .ExecuteAsync();

//                                string fixedBase64 = FixBase64String(attach.Data);

//                                emailDto.Attachments.Add(new AttachmentDto
//                                {
//                                    Id = part.Body.AttachmentId,
//                                    Name = part.Filename,
//                                    Size = part.Body.Size ?? 0,
//                                    Base64Content = fixedBase64
//                                });
//                            }
//                        }
//                    }

//                    emails.Add(emailDto);
//                }

//                return emails;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"❌ Error fetching Gmail emails: {ex.Message}");
//                return new List<EmailDto>();
//            }
//        }

//        //public async Task<EmailDto?> GetEmailByIdAsync(string accessToken, string messageId)
//        //{
//        //    try
//        //    {
//        //        var service = GetGmailService(accessToken);
//        //        var emailReq = service.Users.Messages.Get("me", messageId);
//        //        emailReq.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Full;
//        //        var email = await emailReq.ExecuteAsync();

//        //        var subject = email.Payload.Headers.FirstOrDefault(h => h.Name == "Subject")?.Value;
//        //        var from = email.Payload.Headers.FirstOrDefault(h => h.Name == "From")?.Value;
//        //        var body = GetBody(email.Payload);

//        //        return new EmailDto
//        //        {
//        //            Subject = subject,
//        //            From = from,
//        //            Message = StripHtml(body),
//        //            Attachments = new List<AttachmentDto>() // attachments optional
//        //        };
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Console.WriteLine($"❌ Error fetching Gmail email by ID: {ex.Message}");
//        //        return null;
//        //    }
//        //}

//        // ✅ Get all labels
//        public async Task<IList<Label>> GetAllLabelsAsync(string accessToken)
//        {
//            var credential = GoogleCredential.FromAccessToken(accessToken);
//            var service = new GmailService(new BaseClientService.Initializer
//            {
//                HttpClientInitializer = credential,
//                ApplicationName = "Scansys Gmail Integration"
//            });

//            var request = service.Users.Labels.List("me");
//            var response = await request.ExecuteAsync();
//            return response.Labels ?? new List<Label>();
//        }

//        // ✅ Helpers
//        private static string FixBase64String(string input)
//        {
//            if (string.IsNullOrEmpty(input)) return input;
//            string fixedBase64 = input.Replace('-', '+').Replace('_', '/');
//            switch (fixedBase64.Length % 4)
//            {
//                case 2: fixedBase64 += "=="; break;
//                case 3: fixedBase64 += "="; break;
//            }
//            return fixedBase64;
//        }

//        private static string GetBody(MessagePart payload)
//        {
//            if (payload.Body != null && !string.IsNullOrEmpty(payload.Body.Data))
//                return Base64UrlDecode(payload.Body.Data);

//            if (payload.Parts != null)
//            {
//                foreach (var part in payload.Parts)
//                {
//                    var text = GetBody(part);
//                    if (!string.IsNullOrEmpty(text)) return text;
//                }
//            }
//            return string.Empty;
//        }

//        private static string Base64UrlDecode(string input)
//        {
//            string s = input.Replace('-', '+').Replace('_', '/');
//            switch (s.Length % 4)
//            {
//                case 2: s += "=="; break;
//                case 3: s += "="; break;
//            }
//            return Encoding.UTF8.GetString(Convert.FromBase64String(s));
//        }

//        //public static string StripHtml(string? html)
//        //{
//        //    if (string.IsNullOrWhiteSpace(html)) return string.Empty;
//        //    return Regex.Replace(html, "<.*?>", string.Empty)
//        //                .Replace("&nbsp;", " ")
//        //                .Replace("&amp;", "&")
//        //                .Replace("&lt;", "<")
//        //                .Replace("&gt;", ">")
//        //                .Trim();
//        //}
//        public static string StripHtml(string? html)
//        {
//            if (string.IsNullOrWhiteSpace(html)) return string.Empty;

//            // Remove <style> and <script> tags with their content
//            html = Regex.Replace(html, "<(script|style)[^>]*>.*?</\\1>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);

//            // Remove all remaining HTML tags
//            html = Regex.Replace(html, "<.*?>", string.Empty, RegexOptions.Singleline);

//            // Replace HTML entities
//            html = html.Replace("&nbsp;", " ")
//                       .Replace("&amp;", "&")
//                       .Replace("&lt;", "<")
//                       .Replace("&gt;", ">")
//                       .Trim();

//            // Remove extra whitespace or line breaks
//            html = Regex.Replace(html, @"\s{2,}", " ").Trim();

//            return html;
//        }

//        // DTOs
//        public class EmailDto
//        {

//            public string? Subject { get; set; }
//            public string? From { get; set; }
//            public string? Message { get; set; }
//            public List<AttachmentDto> Attachments { get; set; } = new();
//        }

//        public class AttachmentDto
//        {
//            public string? Id { get; set; }
//            public string? Name { get; set; }
//            public int Size { get; set; }
//            public string? Base64Content { get; set; }
//        }
//    }
//}


