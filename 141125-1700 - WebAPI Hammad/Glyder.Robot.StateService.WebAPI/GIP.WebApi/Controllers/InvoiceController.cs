using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GIP.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly ILogger<InvoiceController> _logger;

        public InvoiceController(DataContext db, ILogger<InvoiceController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // GET: Get all invoices
        [HttpGet]
        public async Task<IActionResult> GetAllInvoices([FromQuery] string? status = null)
        {
            var invoices = await _db.Invoices
                .Include(i => i.Email)
                .Include(i => i.Attachment)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            // Deserialize JSON data for each invoice
            var result = invoices.Select(i =>
            {
                dynamic? invoiceData = null;
                if (!string.IsNullOrEmpty(i.InvoiceItemsJson))
                {
                    try
                    {
                        invoiceData = JsonSerializer.Deserialize<JsonElement>(i.InvoiceItemsJson);
                    }
                    catch { }
                }

                var metadata = invoiceData?.GetProperty("Metadata");
                var sender = invoiceData?.GetProperty("Sender");
                var receiver = invoiceData?.GetProperty("Receiver");

                return new
                {
                    i.Id,
                    i.EmailId,
                    i.EmailType,
                    i.AttachmentId,
                    InvoiceNumber = metadata?.GetProperty("InvoiceNumber").GetString(),
                    InvoiceDate = metadata?.GetProperty("InvoiceDate").GetString(),
                    TotalAmount = metadata?.GetProperty("TotalAmount").GetDecimal(),
                    Currency = metadata?.GetProperty("Currency").GetString(),
                    Sender = sender != null ? new
                    {
                        Name = sender.Value.GetProperty("Name").GetString(),
                        Email = sender.Value.GetProperty("Email").GetString()
                    } : null,
                    Receiver = receiver != null ? new
                    {
                        Name = receiver.Value.GetProperty("Name").GetString(),
                        Email = receiver.Value.GetProperty("Email").GetString()
                    } : null,
                    InvoiceItemsJson = i.InvoiceItemsJson,
                    HeaderInfoJson = i.HeaderInfoJson,
                    i.IsEdited,
                    i.CreatedAt,
                    i.UpdatedAt
                };
            }).ToList();

            return Ok(result);
        }

        // GET: Get invoice by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var invoice = await _db.Invoices
                .Include(i => i.Email)
                .Include(i => i.Attachment)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return NotFound(new { message = "Invoice not found" });

            // Deserialize JSON data
            dynamic? invoiceData = null;
            if (!string.IsNullOrEmpty(invoice.InvoiceItemsJson))
            {
                try
                {
                    invoiceData = JsonSerializer.Deserialize<JsonElement>(invoice.InvoiceItemsJson);
                }
                catch { }
            }

            return Ok(new
            {
                invoice.Id,
                invoice.EmailId,
                invoice.EmailType,
                invoice.AttachmentId,
                InvoiceData = invoiceData != null ? JsonSerializer.Deserialize<object>(invoice.InvoiceItemsJson!) : null,
                HeaderInfo = !string.IsNullOrEmpty(invoice.HeaderInfoJson) 
                    ? JsonSerializer.Deserialize<object>(invoice.HeaderInfoJson) 
                    : null,
                invoice.IsEdited,
                invoice.CreatedAt,
                invoice.UpdatedAt
            });
        }

        // PUT: Update invoice (Edit form)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvoice(int id, [FromBody] UpdateInvoiceRequest request)
        {
            var invoice = await _db.Invoices.FindAsync(id);
            if (invoice == null)
                return NotFound(new { message = "Invoice not found" });

            // Deserialize existing invoice data
            dynamic? invoiceData = null;
            if (!string.IsNullOrEmpty(invoice.InvoiceItemsJson))
            {
                try
                {
                    invoiceData = JsonSerializer.Deserialize<JsonElement>(invoice.InvoiceItemsJson);
                }
                catch { }
            }

            // Update invoice data from request
            if (invoiceData != null && request.InvoiceData != null)
            {
                // Merge request data with existing data
                var updatedData = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(request.InvoiceData));
                
                // Update the invoice JSON with merged data
                invoice.InvoiceItemsJson = JsonSerializer.Serialize(updatedData, new JsonSerializerOptions 
                { 
                    WriteIndented = false,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                });
            }
            else if (request.InvoiceData != null)
            {
                // If no existing data, use request data directly
                invoice.InvoiceItemsJson = JsonSerializer.Serialize(request.InvoiceData, new JsonSerializerOptions 
                { 
                    WriteIndented = false,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                });
            }

            invoice.IsEdited = true;
            invoice.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            _logger.LogInformation($"Invoice {id} updated successfully");
            return Ok(new { message = "Invoice updated successfully", invoice.Id });
        }

        // DELETE: Delete invoice
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var invoice = await _db.Invoices.FindAsync(id);
            if (invoice == null)
                return NotFound(new { message = "Invoice not found" });

            _db.Invoices.Remove(invoice);
            await _db.SaveChangesAsync();

            _logger.LogInformation($"Invoice {id} deleted successfully");
            return Ok(new { message = "Invoice deleted successfully" });
        }
    }

    // DTOs
    public class UpdateInvoiceRequest
    {
        public object? InvoiceData { get; set; } // Complete invoice data structure (Sender, Receiver, Metadata, Rows, Columns, PpsData)
    }
}

