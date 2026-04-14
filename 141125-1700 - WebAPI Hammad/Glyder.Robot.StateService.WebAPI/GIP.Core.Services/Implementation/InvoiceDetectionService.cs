#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GIP.Core.Services
{
    public class InvoiceDetectionService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<InvoiceDetectionService> _logger;

        public InvoiceDetectionService(
            IConfiguration configuration,
            ILogger<InvoiceDetectionService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Quick check if email/attachment might be an invoice (before AI processing)
        /// </summary>
        public bool IsLikelyInvoice(string? emailSubject, string? senderEmail, string? attachmentName)
        {
            // Check if invoice detection is enabled
            var enableFiltering = _configuration.GetValue<bool>("InvoiceFiltering:Enabled", true);
            if (!enableFiltering)
                return true; // If filtering disabled, process all PDF/XML

            // 1. Check email subject for invoice keywords (multilingual support)
            if (!string.IsNullOrEmpty(emailSubject))
            {
                var subjectLower = emailSubject.ToLowerInvariant();
                
                // Get keywords from config, or use default multilingual keywords
                var configKeywords = _configuration.GetSection("InvoiceFiltering:SubjectKeywords")
                    .Get<string[]>();
                
                var invoiceKeywords = configKeywords != null && configKeywords.Length > 0
                    ? configKeywords
                    : GetDefaultMultilingualKeywords(); // Fallback to multilingual defaults

                if (invoiceKeywords.Any(keyword => 
                    subjectLower.Contains(keyword.ToLowerInvariant())))
                {
                    _logger.LogInformation($"✅ Email subject suggests invoice: {emailSubject}");
                    return true;
                }
            }

            // 2. Check sender email domain (whitelist from config)
            if (!string.IsNullOrEmpty(senderEmail))
            {
                var whitelistDomains = _configuration.GetSection("InvoiceFiltering:SenderWhitelist")
                    .Get<string[]>() ?? Array.Empty<string>();

                if (whitelistDomains.Any())
                {
                    var senderDomain = senderEmail.Split('@').LastOrDefault()?.ToLowerInvariant();
                    if (!string.IsNullOrEmpty(senderDomain) && 
                        whitelistDomains.Any(domain => senderDomain.Contains(domain.ToLowerInvariant())))
                    {
                        _logger.LogInformation($"✅ Sender domain in whitelist: {senderEmail}");
                        return true;
                    }
                }
            }

            // 3. Check attachment filename patterns (multilingual support)
            if (!string.IsNullOrEmpty(attachmentName))
            {
                var fileNameLower = attachmentName.ToLowerInvariant();
                
                // Get patterns from config, or use default multilingual patterns
                var configPatterns = _configuration.GetSection("InvoiceFiltering:FilenamePatterns")
                    .Get<string[]>();
                
                var invoicePatterns = configPatterns != null && configPatterns.Length > 0
                    ? configPatterns
                    : GetDefaultMultilingualFilenamePatterns(); // Fallback to multilingual defaults

                if (invoicePatterns.Any(pattern => 
                    Regex.IsMatch(fileNameLower, pattern, RegexOptions.IgnoreCase)))
                {
                    _logger.LogInformation($"✅ Filename suggests invoice: {attachmentName}");
                    return true;
                }
            }

            _logger.LogInformation($"⛔ Email/attachment doesn't match invoice patterns - skipping");
            return false;
        }

        /// <summary>
        /// Verify with AI if the PDF/XML is actually an invoice
        /// </summary>
        public async Task<bool> VerifyIsInvoiceAsync(string filePath, InvoiceAIService aiService)
        {
            try
            {
                // Call AI with a lightweight check endpoint (if available)
                var verifyEndpoint = _configuration["AI:VerifyEndpoint"];
                
                if (string.IsNullOrEmpty(verifyEndpoint))
                {
                    // If no verify endpoint configured, skip AI verification
                    // Rely on pattern matching only (Layer 1)
                    _logger.LogInformation("No verify endpoint configured - skipping AI verification, relying on pattern matching");
                    return true; // If pattern matching passed, assume it's an invoice
                }

                // Use dedicated verification endpoint
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                var base64Content = Convert.ToBase64String(fileBytes);
                var fileName = Path.GetFileName(filePath);

                var request = new
                {
                    file = base64Content,
                    fileName = fileName,
                    action = "verify" // Tell AI this is just a verification check
                };

                using var http = new HttpClient();
                var json = System.Text.Json.JsonSerializer.Serialize(request);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var apiKey = _configuration["AI:ApiKey"];
                if (!string.IsNullOrEmpty(apiKey))
                {
                    http.DefaultRequestHeaders.Clear();
                    http.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                }

                var response = await http.PostAsync(verifyEndpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"AI verification failed: {response.StatusCode}");
                    return false;
                }

                var verifyResult = System.Text.Json.JsonSerializer.Deserialize<InvoiceVerificationResult>(
                    responseContent,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return verifyResult?.IsInvoice == true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error verifying invoice: {filePath}");
                return false; // If verification fails, skip it
            }
        }

        /// <summary>
        /// Get default multilingual invoice keywords for subject matching
        /// </summary>
        private string[] GetDefaultMultilingualKeywords()
        {
            return new[]
            {
                // English
                "invoice", "bill", "billing", "receipt", "payment",
                "statement", "due", "amount", "payable", "tax invoice",
                "commercial invoice", "proforma", "quote", "quotation",
                
                // Dutch
                "factuur", "rekening", "betaling", "nota", "afrekening",
                "belasting factuur", "commerciële factuur",
                
                // French
                "facture", "note", "paiement", "reçu", "relevé",
                "facture commerciale", "facture proforma", "devis",
                
                // German
                "rechnung", "rechnungen", "zahlung", "quittung", "beleg",
                "steuerrechnung", "handelsrechnung", "angebot",
                
                // Spanish
                "factura", "recibo", "pago", "nota", "estado de cuenta",
                "factura comercial", "factura proforma", "cotización",
                
                // Italian
                "fattura", "ricevuta", "pagamento", "nota", "estratto conto",
                "fattura commerciale", "fattura proforma", "preventivo",
                
                // Portuguese
                "fatura", "recibo", "pagamento", "nota", "extrato",
                "fatura comercial", "fatura proforma", "cotação",
                
                // Polish
                "faktura", "rachunek", "płatność", "paragon", "wyciąg",
                "faktura vat", "faktura handlowa", "oferta",
                
                // Russian
                "счет", "счет-фактура", "оплата", "квитанция", "выписка",
                "коммерческий счет", "коммерческий счет-фактура",
                
                // Chinese (Simplified)
                "发票", "账单", "付款", "收据", "对账单",
                "商业发票", "形式发票", "报价单",
                
                // Japanese
                "請求書", "明細書", "支払い", "領収書", "計算書",
                "商業送り状", "見積書"
            };
        }

        /// <summary>
        /// Get default multilingual filename patterns
        /// </summary>
        private string[] GetDefaultMultilingualFilenamePatterns()
        {
            return new[]
            {
                // English patterns
                @"invoice", @"inv-", @"inv_", @"bill", @"receipt",
                @"statement", @"payment", @"tax", @"commercial",
                
                // Dutch patterns
                @"factuur", @"fact-", @"fact_", @"rekening", @"nota",
                
                // French patterns
                @"facture", @"fact-", @"fact_", @"note", @"devis",
                
                // German patterns
                @"rechnung", @"rech-", @"rech_", @"quittung",
                
                // Spanish patterns
                @"factura", @"fact-", @"fact_", @"recibo",
                
                // Italian patterns
                @"fattura", @"fatt-", @"fatt_", @"ricevuta",
                
                // Portuguese patterns
                @"fatura", @"fat-", @"fat_", @"recibo",
                
                // Polish patterns
                @"faktura", @"fakt-", @"fakt_", @"rachunek",
                
                // Russian patterns (Cyrillic)
                @"счет", @"счет-фактура",
                
                // Chinese patterns
                @"发票", @"账单",
                
                // Japanese patterns
                @"請求書", @"明細書"
            };
        }
    }

    public class InvoiceVerificationResult
    {
        public bool IsInvoice { get; set; }
        public double? Confidence { get; set; }
        public string? DocumentType { get; set; } // "invoice", "receipt", "statement", etc.
    }
}
