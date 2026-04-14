using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using GIP.Core.Services;
using GIP.Core.ViewModels.Dto.Request;

namespace GIP.WebApi.Controllers
{
    /// <summary>
    /// Cloud API for the on-premises IMAP Fetch Agent.
    /// Accepts email metadata + attachments; idempotent by Message-ID.
    /// </summary>
    [ApiController]
    [Route("api/imap-ingest")]
    public class ImapEmailIngestController : ControllerBase
    {
        private readonly ImapEmailIngestService _ingestService;
        private readonly ILogger<ImapEmailIngestController> _logger;

        public ImapEmailIngestController(ImapEmailIngestService ingestService, ILogger<ImapEmailIngestController> logger)
        {
            _ingestService = ingestService;
            _logger = logger;
        }

        /// <summary>
        /// Ingest an email from the Invoices_In folder. Idempotent: same Message-ID returns 200 without duplicate processing.
        /// </summary>
        /// <param name="metadata">JSON string of ImapEmailIngestMetadata (MessageId, Subject, From, ReceivedDate, MailboxEmail, etc.).</param>
        /// <param name="attachments">One or more files (.pdf, .xml, .ubl).</param>
        [HttpPost("invoices")]
        [RequestSizeLimit(100_000_000)] // 100 MB
        public async Task<IActionResult> IngestInvoices([FromForm] string metadata, [FromForm] IFormFileCollection? attachments)
        {
            return await IngestAsync(metadata, "Invoices", attachments);
        }

        /// <summary>
        /// Ingest an email from the Orders_In folder. Idempotent by Message-ID.
        /// </summary>
        /// <param name="metadata">JSON string of ImapEmailIngestMetadata.</param>
        /// <param name="attachments">One or more files (.xml, .json, .pdf).</param>
        [HttpPost("orders")]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> IngestOrders([FromForm] string metadata, [FromForm] IFormFileCollection? attachments)
        {
            return await IngestAsync(metadata, "Orders", attachments);
        }

        /// <summary>
        /// Ingest an email from the OrderConfirmations_In folder. Idempotent by Message-ID.
        /// </summary>
        /// <param name="metadata">JSON string of ImapEmailIngestMetadata.</param>
        /// <param name="attachments">One or more files (.xml, .pdf).</param>
        [HttpPost("orderconfirmations")]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> IngestOrderConfirmations([FromForm] string metadata, [FromForm] IFormFileCollection? attachments)
        {
            return await IngestAsync(metadata, "OrderConfirmations", attachments);
        }

        private async Task<IActionResult> IngestAsync(string metadataJson, string folderType, IFormFileCollection? attachments)
        {
            if (string.IsNullOrWhiteSpace(metadataJson))
                return BadRequest("metadata is required (JSON string).");

            ImapEmailIngestMetadata? metadata;
            try
            {
                metadata = JsonSerializer.Deserialize<ImapEmailIngestMetadata>(metadataJson);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Invalid metadata JSON for IMAP ingest.");
                return BadRequest("Invalid metadata JSON.");
            }

            if (metadata == null || string.IsNullOrWhiteSpace(metadata.MessageId))
                return BadRequest("metadata.MessageId is required.");

            var attachmentList = new List<(string FileName, string ContentType, Stream Stream, int Size)>();
            if (attachments != null)
            {
                foreach (var file in attachments)
                {
                    if (file.Length == 0) continue;
                    var stream = file.OpenReadStream();
                    try
                    {
                        attachmentList.Add((file.FileName ?? "attachment", file.ContentType ?? "application/octet-stream", stream, (int)file.Length));
                    }
                    catch
                    {
                        await stream.DisposeAsync();
                        throw;
                    }
                }
            }

            try
            {
                foreach (var att in attachmentList)
                {
                    if (att.Stream.CanSeek)
                        att.Stream.Position = 0;
                }

                var (alreadyIngested, entity) = await _ingestService.IngestAsync(metadata, folderType, attachmentList);

                if (alreadyIngested)
                    return Ok(new { message = "Already ingested (idempotent).", messageId = metadata.MessageId, folderType });

                return Ok(new
                {
                    message = "Ingested successfully.",
                    messageId = metadata.MessageId,
                    folderType,
                    emailId = entity!.Id,
                    attachmentCount = entity.ImapAttachments?.Count ?? 0
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            finally
            {
                foreach (var att in attachmentList)
                    await att.Stream.DisposeAsync();
            }
        }
    }
}
