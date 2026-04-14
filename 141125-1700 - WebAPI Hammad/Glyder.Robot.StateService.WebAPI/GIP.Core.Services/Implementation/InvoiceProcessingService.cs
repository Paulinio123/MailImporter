#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using System.Text.Json;

namespace GIP.Core.Services
{
    public class InvoiceProcessingService
    {
        private readonly InvoiceAIService _aiService;
        private readonly InvoiceDetectionService _detectionService;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<InvoiceProcessingService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public InvoiceProcessingService(
            InvoiceAIService aiService,
            InvoiceDetectionService detectionService,
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<InvoiceProcessingService> logger,
            IHttpClientFactory httpClientFactory)
        {
            _aiService = aiService;
            _detectionService = detectionService;
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Process all PDF attachments for an email. If 2+ PDFs and merge is enabled: detect which PDF is the invoice,
        /// merge the others into it, then process the merged file as a single invoice (Gmail, Outlook, IMAP).
        /// </summary>
        public async System.Threading.Tasks.Task ProcessEmailPdfAttachmentsAsync(
            int emailId,
            string emailType,
            string? emailSubject,
            string? senderEmail,
            IReadOnlyList<(int AttachmentId, string FilePath, string AttachmentName)> pdfAttachments)
        {
            if (pdfAttachments == null || pdfAttachments.Count == 0)
                return;
            var valid = pdfAttachments.Where(t => File.Exists(t.FilePath)).ToList();
            if (valid.Count == 0)
                return;

            var mergeEnabled = _configuration.GetValue("InvoiceProcessing:MergeMultiplePdfsIntoInvoice", true);
            if (!mergeEnabled || valid.Count < 2)
            {
                foreach (var t in valid)
                {
                    await ProcessInvoiceAttachmentAsync(emailId, emailType, t.AttachmentId, t.FilePath, emailSubject, senderEmail, t.AttachmentName);
                }
                return;
            }

            // 2+ PDFs: detect which is the invoice (AI or heuristic), merge others into it, process merged file once
            _logger.LogInformation("Email has {Count} PDFs - detecting invoice and merging others.", valid.Count);
            var useHeuristic = _configuration.GetValue("InvoiceProcessing:UseHeuristicToDetectInvoicePdf", false);
            int invoiceIndex = useHeuristic
                ? DetectInvoicePdfIndexByHeuristic(valid, emailSubject, senderEmail)
                : await DetectInvoicePdfIndexAsync(valid.Select(t => t.FilePath).ToList());
            var mainPath = valid[invoiceIndex].FilePath;
            var mainId = valid[invoiceIndex].AttachmentId;
            var mainName = valid[invoiceIndex].AttachmentName;
            var otherPaths = valid.Where((_, i) => i != invoiceIndex).Select(t => t.FilePath).ToList();
            var mergeOrder = new List<string> { mainPath };
            mergeOrder.AddRange(otherPaths);

            var dir = Path.GetDirectoryName(mainPath) ?? Path.GetTempPath();
            var baseName = string.IsNullOrEmpty(mainName) ? "invoice" : Path.GetFileNameWithoutExtension(mainName);
            var safeBase = string.Join("_", (baseName ?? "invoice").Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
            if (string.IsNullOrEmpty(safeBase)) safeBase = "invoice";
            var mergedFileName = $"merged_{safeBase}.pdf";
            var mergedPath = Path.Combine(dir, mergedFileName);
            if (File.Exists(mergedPath))
                mergedPath = Path.Combine(dir, $"merged_{safeBase}_{Guid.NewGuid():N}.pdf");
            if (!PdfMergeHelper.MergePdfs(mergeOrder, mergedPath))
            {
                _logger.LogWarning("PDF merge failed - processing main invoice PDF only.");
                await ProcessInvoiceAttachmentAsync(emailId, emailType, mainId, mainPath, emailSubject, senderEmail, mainName);
                return;
            }

            _logger.LogInformation("Merged {Count} PDFs into {Path} (filename: merged_{Name}.pdf); processing as single invoice.", mergeOrder.Count, mergedPath, safeBase);
            await ProcessInvoiceAttachmentAsync(emailId, emailType, mainId, mergedPath, emailSubject, senderEmail, mainName ?? "merged.pdf");
            // Update the attachment's stored path to the merged PDF so the saved path points to the merged file
            await UpdateAttachmentPathToMergedAsync(emailType, mainId, mergedPath);
        }

        /// <summary>
        /// After merging, update the attachment record so the stored path points to the merged PDF (not the original).
        /// </summary>
        private async System.Threading.Tasks.Task UpdateAttachmentPathToMergedAsync(string emailType, int attachmentId, string mergedPath)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                var relPath = Path.GetRelativePath(Directory.GetCurrentDirectory(), mergedPath).Replace('\\', '/');
                if (string.Equals(emailType, "imap", StringComparison.OrdinalIgnoreCase))
                {
                    var att = await db.ImapAttachments.FindAsync(attachmentId);
                    if (att != null) { att.FilePath = mergedPath; await db.SaveChangesAsync(); }
                }
                else if (string.Equals(emailType, "gmail", StringComparison.OrdinalIgnoreCase))
                {
                    var att = await db.Attachments.FindAsync(attachmentId);
                    if (att != null) { att.Url = "/" + relPath; await db.SaveChangesAsync(); }
                }
                else if (string.Equals(emailType, "outlook", StringComparison.OrdinalIgnoreCase))
                {
                    var att = await db.OutlookAttachments.FindAsync(attachmentId);
                    if (att != null) { att.FileUrl = relPath; await db.SaveChangesAsync(); }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not update attachment path to merged file for AttachmentId={AttachmentId}.", attachmentId);
            }
        }

        /// <summary>
        /// Pick which PDF is the invoice by filename/subject/sender (no AI). Use when AI is not desired for detection.
        /// </summary>
        private int DetectInvoicePdfIndexByHeuristic(
            IReadOnlyList<(int AttachmentId, string FilePath, string AttachmentName)> valid,
            string? emailSubject,
            string? senderEmail)
        {
            for (int i = 0; i < valid.Count; i++)
            {
                if (_detectionService.IsLikelyInvoice(emailSubject, senderEmail, valid[i].AttachmentName ?? Path.GetFileName(valid[i].FilePath)))
                {
                    _logger.LogInformation("Detected invoice PDF by filename/subject at index {Index}: {Name}.", i, valid[i].AttachmentName);
                    return i;
                }
            }
            _logger.LogInformation("No PDF matched invoice heuristic; using first as main: {Name}.", valid[0].AttachmentName);
            return 0;
        }

        /// <summary>
        /// Run AI extraction on each PDF; return index of the first that looks like an invoice. If none, return 0.
        /// </summary>
        private async System.Threading.Tasks.Task<int> DetectInvoicePdfIndexAsync(IReadOnlyList<string> paths)
        {
            for (int i = 0; i < paths.Count; i++)
            {
                var result = await _aiService.ExtractInvoiceDataAsync(paths[i]);
                if (result != null && IsValidInvoiceData(result))
                {
                    _logger.LogInformation("Detected invoice PDF by AI at index {Index}: {Path}.", i, Path.GetFileName(paths[i]));
                    return i;
                }
            }
            _logger.LogInformation("No PDF validated as invoice by AI; using first as main: {Path}.", Path.GetFileName(paths[0]));
            return 0;
        }

        public async Task<bool> ProcessInvoiceAttachmentAsync(
            int emailId, 
            string emailType, 
            int attachmentId, 
            string attachmentFilePath,
            string? emailSubject = null,
            string? senderEmail = null,
            string? attachmentName = null)
        {
            try
            {
                _logger.LogInformation($"🚀 Starting invoice processing - EmailId: {emailId}, AttachmentId: {attachmentId}, FilePath: {attachmentFilePath}, AttachmentName: {attachmentName ?? "N/A"}");
                
                // Verify file exists
                if (!File.Exists(attachmentFilePath))
                {
                    _logger.LogError($"❌ Attachment file does not exist: {attachmentFilePath}");
                    return false;
                }
                
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();

                // Check if invoice already exists for this attachment
                var existingInvoice = await db.Invoices
                    .FirstOrDefaultAsync(i => i.EmailId == emailId && i.AttachmentId == attachmentId);

                // Check if invoice exists but doesn't have extracted data
                bool hasExtractedData = existingInvoice != null && 
                    (!string.IsNullOrEmpty(existingInvoice.InvoiceItemsJson) ||
                     !string.IsNullOrEmpty(existingInvoice.HeaderInfoJson));

                if (existingInvoice != null && hasExtractedData)
                {
                    _logger.LogInformation($"✅ Invoice already processed with data for attachment {attachmentId} - skipping to avoid duplication");
                    return true;
                }

                if (existingInvoice != null && !hasExtractedData)
                {
                    _logger.LogInformation($"🔄 Invoice exists but lacks extracted data for attachment {attachmentId} - re-extracting...");
                }

                // ✅ Step 1: Quick filter - Check if likely an invoice (subject, sender, filename)
                if (!_detectionService.IsLikelyInvoice(emailSubject, senderEmail, attachmentName ?? Path.GetFileName(attachmentFilePath)))
                {
                    _logger.LogInformation($"⛔ Skipping non-invoice attachment: {attachmentName}");
                    return false;
                }

                _logger.LogInformation($"📄 Processing invoice from attachment: {attachmentFilePath}");

                // ✅ Step 2: Call AI API to extract invoice data
                _logger.LogInformation($"   🔄 Calling AI service to extract invoice data...");
                var extractionResult = await _aiService.ExtractInvoiceDataAsync(attachmentFilePath);

                if (extractionResult == null)
                {
                    _logger.LogWarning($"   ❌ Failed to extract invoice data from {attachmentFilePath} - not an invoice or extraction failed");
                    return false;
                }

                _logger.LogInformation($"   ✅ AI extraction completed. Checking validation...");
                _logger.LogInformation($"   📊 Extraction summary - InvoiceNumber: {extractionResult.Metadata?.InvoiceNumber ?? "N/A"}, TotalAmount: {extractionResult.Metadata?.TotalAmount ?? 0}, Rows: {extractionResult.Rows?.Count ?? 0}, HasPpsData: {extractionResult.PpsData != null}");

                // ✅ Step 3: Validate extracted data - must have invoice-like data
                var isValid = IsValidInvoiceData(extractionResult);
                if (!isValid)
                {
                    _logger.LogWarning($"   ❌ Extracted data doesn't look like an invoice - skipping: {attachmentName}");
                    _logger.LogInformation($"   💡 Validation details logged above. Check if invoice_number, total_amount, or PPS data is missing.");
                    return false;
                }

                _logger.LogInformation($"   ✅ Validation passed. Saving to database...");

                // Forward same attachment to external AddTask API (if configured)
                await SendAttachmentToExternalAddTaskAsync(attachmentFilePath, attachmentName ?? Path.GetFileName(attachmentFilePath), senderEmail);

                // Update existing invoice or create new one
                InvoiceEntity invoice;
                if (existingInvoice != null)
                {
                    // Update existing invoice with extracted data
                    invoice = existingInvoice;
                    _logger.LogInformation($"   📝 Updating existing invoice ID={invoice.Id} with extracted data");
                }
                else
                {
                    // Create new invoice entity
                    invoice = new InvoiceEntity
                    {
                        EmailId = emailId,
                        EmailType = emailType,
                        AttachmentId = attachmentId,
                        CreatedAt = DateTime.UtcNow
                    };
                    await db.Invoices.AddAsync(invoice);
                    _logger.LogInformation($"   📝 Creating new invoice record");
                }

                // Store complete invoice data as JSON
                // InvoiceItemsJson: Contains rows, columns, PPS data, sender, receiver, and metadata
                invoice.InvoiceItemsJson = JsonSerializer.Serialize(new
                {
                    Sender = extractionResult.Sender,
                    Receiver = extractionResult.Receiver,
                    Metadata = extractionResult.Metadata,
                    Rows = extractionResult.Rows,
                    Columns = extractionResult.Columns,
                    PpsData = extractionResult.PpsData
                }, new JsonSerializerOptions 
                { 
                    WriteIndented = false,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                });
                
                // Store complete header-info JSON (raw response from API)
                invoice.HeaderInfoJson = extractionResult.Metadata?.HeaderInfoData != null
                    ? JsonSerializer.Serialize(extractionResult.Metadata.HeaderInfoData, new JsonSerializerOptions 
                    { 
                        WriteIndented = false,
                        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                    })
                    : null;
                
                invoice.UpdatedAt = DateTime.UtcNow;
                invoice.IsEdited = false;

                await db.SaveChangesAsync();

                var invoiceNumber = extractionResult.Metadata?.InvoiceNumber ?? "N/A";
                _logger.LogInformation($"✅ Invoice {(existingInvoice != null ? "updated" : "created")} successfully: ID={invoice.Id}, InvoiceNumber={invoiceNumber}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing invoice for attachment {attachmentId}");
                return false;
            }
        }

        /// <summary>
        /// Validates if extracted data actually looks like an invoice
        /// </summary>
        private bool IsValidInvoiceData(InvoiceExtractionResult result)
        {
            // Must have at least one of these to be considered an invoice:
            // 1. Invoice number
            // 2. Sender OR Receiver info (Email, VAT, IBAN from header-info)
            // 3. Total amount
            // 4. Invoice items/rows (from PPS endpoint)

            bool hasInvoiceNumber = !string.IsNullOrEmpty(result.Metadata?.InvoiceNumber);
            bool hasSenderOrReceiver = (result.Sender != null && 
                (!string.IsNullOrEmpty(result.Sender.Name) || 
                 !string.IsNullOrEmpty(result.Sender.Email) || 
                 !string.IsNullOrEmpty(result.Sender.TaxId) ||
                 !string.IsNullOrEmpty(result.Sender.Iban))) ||
                (result.Receiver != null && 
                (!string.IsNullOrEmpty(result.Receiver.Name) || 
                 !string.IsNullOrEmpty(result.Receiver.Email) || 
                 !string.IsNullOrEmpty(result.Receiver.TaxId)));
            bool hasTotalAmount = result.Metadata?.TotalAmount.HasValue == true;
            bool hasItems = result.Rows != null && result.Rows.Any();
            bool hasPpsData = result.PpsData != null && 
                ((result.PpsData.Header != null && result.PpsData.Header.Any()) || 
                 (result.PpsData.Words != null && result.PpsData.Words.Any()));
            
            // Log PPS data check for debugging
            if (result.PpsData != null)
            {
                _logger.LogInformation($"   PPS data check: Header={result.PpsData.Header?.Count ?? 0}, Words={result.PpsData.Words?.Count ?? 0}, HasPpsData={hasPpsData}");
            }

            // At least 2 of these criteria must be met (or have PPS data which indicates table structure)
            int criteriaMet = 0;
            if (hasInvoiceNumber) criteriaMet++;
            if (hasSenderOrReceiver) criteriaMet++;
            if (hasTotalAmount) criteriaMet++;
            if (hasItems) criteriaMet++;
            if (hasPpsData) criteriaMet++; // PPS data is a strong indicator

            // More lenient validation: Accept if we have:
            // 1. At least 2 criteria, OR
            // 2. PPS data (table structure), OR
            // 3. At least 1 criteria AND it's a strong indicator (invoice number or total amount)
            bool isValid = criteriaMet >= 2 || 
                          hasPpsData || 
                          (criteriaMet >= 1 && (hasInvoiceNumber || hasTotalAmount));

            // Always log validation details for debugging
            _logger.LogInformation($"   🔍 Validation check - Criteria met: {criteriaMet}/5 (InvoiceNumber: {hasInvoiceNumber}, Sender/Receiver: {hasSenderOrReceiver}, TotalAmount: {hasTotalAmount}, Items: {hasItems}, PpsData: {hasPpsData})");
            
            if (!isValid)
            {
                _logger.LogWarning($"   ❌ Invoice validation FAILED - Need at least 2 criteria, PPS data, or 1 strong indicator (invoice number/total)");
                _logger.LogInformation($"   📋 Details:");
                _logger.LogInformation($"      - InvoiceNumber: {hasInvoiceNumber} (value: '{result.Metadata?.InvoiceNumber ?? "null"}')");
                _logger.LogInformation($"      - Sender/Receiver: {hasSenderOrReceiver} (Sender: {result.Sender != null}, Receiver: {result.Receiver != null})");
                _logger.LogInformation($"      - TotalAmount: {hasTotalAmount} (value: {result.Metadata?.TotalAmount ?? 0})");
                _logger.LogInformation($"      - Items: {hasItems} (count: {result.Rows?.Count ?? 0})");
                _logger.LogInformation($"      - PpsData: {hasPpsData} (Header: {result.PpsData?.Header?.Count ?? 0}, Words: {result.PpsData?.Words?.Count ?? 0})");
            }
            else
            {
                _logger.LogInformation($"   ✅ Invoice validation PASSED");
            }

            return isValid;
        }

        /// <summary>
        /// Sends the same PDF attachment to the external AddTask API (e.g. http://75.119.153.149:888/api/Task/AddTask).
        /// Configure ExternalTaskApi:AddTaskUrl and optional Token, Administration, IBAN, VAT, PORegex in appsettings.
        /// </summary>
        private async System.Threading.Tasks.Task SendAttachmentToExternalAddTaskAsync(string filePath, string fileName, string? senderMailAddress)
        {
            var url = _configuration["ExternalTaskApi:AddTaskUrl"]?.Trim();
            if (string.IsNullOrEmpty(url))
                return;

            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("ExternalTaskApi: attachment file not found: {Path}", filePath);
                    return;
                }

                var pdfBytes = await File.ReadAllBytesAsync(filePath);
                var pdfBase64 = Convert.ToBase64String(pdfBytes);

                var processId = _configuration.GetValue("ExternalTaskApi:ProcessID", 101);
                var administration = _configuration["ExternalTaskApi:Administration"] ?? "";
                var iban = _configuration["ExternalTaskApi:IBAN"] ?? "";
                var vat = _configuration["ExternalTaskApi:VAT"] ?? "";
                var poRegex = _configuration["ExternalTaskApi:PORegex"] ?? ".*";

                var payload = new Dictionary<string, object>
                {
                    ["pdf"] = pdfBase64,
                    ["fileName"] = fileName,
                    ["processID"] = processId,
                    ["administration"] = administration,
                    ["iban"] = iban,
                    ["vat"] = vat,
                    ["poRegex"] = poRegex,
                    ["emailAddress"] = senderMailAddress ?? "",
                    ["senderMailAddress"] = senderMailAddress ?? "",
                    ["isActive"] = true,
                    ["isLive"] = true
                };

                using var http = _httpClientFactory.CreateClient();
                using var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
                var token = _configuration["ExternalTaskApi:Token"]?.Trim();
                if (!string.IsNullOrEmpty(token))
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await http.SendAsync(request);
                if (response.IsSuccessStatusCode)
                    _logger.LogInformation("ExternalTaskApi: AddTask succeeded for {FileName}", fileName);
                else
                    _logger.LogWarning("ExternalTaskApi: AddTask failed for {FileName}, status {StatusCode}", fileName, response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ExternalTaskApi: failed to send attachment {FileName} to AddTask", fileName);
            }
        }
    }
}

