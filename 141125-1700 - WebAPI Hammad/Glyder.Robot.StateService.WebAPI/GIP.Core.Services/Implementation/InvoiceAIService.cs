#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;

namespace GIP.Core.Services
{
    public class InvoiceAIService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<InvoiceAIService> _logger;

        public InvoiceAIService(
            IHttpClientFactory httpClientFactory, 
            IConfiguration configuration,
            ILogger<InvoiceAIService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }
        
        /// <summary>
        /// Gets a named HttpClient instance for AI service calls
        /// </summary>
        private HttpClient GetHttpClient()
        {
            return _httpClientFactory.CreateClient(nameof(InvoiceAIService));
        }

        /// <summary>
        /// Extracts invoice data by calling two AI endpoints:
        /// 1. /stage/header-info - Gets IBAN, VAT, Email
        /// 2. /stage/pps - Gets table structure (header and words/rows)
        /// </summary>
        public async Task<InvoiceExtractionResult?> ExtractInvoiceDataAsync(string filePath)
        {
            try
            {
                var aiEndpoint = _configuration["AI:Endpoint"] 
                    ?? throw new Exception("AI endpoint not configured in appsettings.json");

                // Read PDF file
                if (!File.Exists(filePath))
                {
                    _logger.LogError($"File not found: {filePath}");
                    return null;
                }

                var fileName = Path.GetFileName(filePath);
                _logger.LogInformation($"Extracting invoice data from: {fileName}");

                // Step 1: Call /stage/header-info to get IBAN, VAT, Email
                _logger.LogInformation($"   📞 Step 1: Calling header-info endpoint...");
                var headerInfo = await GetHeaderInfoAsync(aiEndpoint, filePath);
                if (headerInfo == null)
                {
                    _logger.LogWarning($"   ⚠️ Failed to get header info from {fileName} - continuing anyway");
                    // Continue anyway, header info might not be critical
                }
                else
                {
                    _logger.LogInformation($"   ✅ Header-info received");
                }

                // Step 2: Call /stage/pps to get table structure
                _logger.LogInformation($"   📞 Step 2: Calling PPS endpoint...");
                var ppsData = await GetPpsDataAsync(aiEndpoint, filePath);
                if (ppsData == null)
                {
                    _logger.LogError($"   ❌ Failed to get PPS data from {fileName} - this is critical!");
                    return null;
                }
                else
                {
                    _logger.LogInformation($"   ✅ PPS data received");
                }

                // Transform the AI response into our InvoiceExtractionResult format
                var result = TransformToInvoiceExtractionResult(headerInfo, ppsData);

                _logger.LogInformation($"✅ Invoice data extracted successfully from {fileName}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling AI API for file: {filePath}");
                return null;
            }
        }

        /// <summary>
        /// Calls /stage/header-info endpoint to get IBAN, VAT, Email
        /// </summary>
        private async Task<HeaderInfoResponse?> GetHeaderInfoAsync(string baseEndpoint, string filePath)
        {
            try
            {
                var endpoint = $"{baseEndpoint.TrimEnd('/')}/stage/header-info";
                _logger.LogInformation($"Calling header-info endpoint: {endpoint}");

                var fileBytes = await File.ReadAllBytesAsync(filePath);
                var fileName = Path.GetFileName(filePath);
                
                using var content = new MultipartFormDataContent();
                content.Add(new ByteArrayContent(fileBytes), "file", fileName);

                // Create request with API key if configured
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = content
                };

                var apiKey = _configuration["AI:ApiKey"];
                if (!string.IsNullOrEmpty(apiKey))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
                }

                // Use HttpClientFactory to get a client (handles disposal properly)
                using var httpClient = GetHttpClient();
                using var response = await httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Header-info API error: {response.StatusCode} - {responseContent}");
                    return null;
                }

                // Try to parse response - it might be wrapped in "response" object or be direct
                HeaderInfoResponse? result = null;
                try
                {
                    // First try to parse as wrapped structure
                    var wrappedResult = JsonSerializer.Deserialize<Dictionary<string, object>>(
                        responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    if (wrappedResult != null && wrappedResult.ContainsKey("response"))
                    {
                        // Wrapped in "response" key
                        var responseData = JsonSerializer.Serialize(wrappedResult["response"]);
                        var responseObj = JsonSerializer.Deserialize<HeaderInfoResponseData>(
                            responseData,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );
                        result = new HeaderInfoResponse { Response = responseObj };
                    }
                    else
                    {
                        // Direct structure - parse directly
                        result = JsonSerializer.Deserialize<HeaderInfoResponse>(
                            responseContent,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );
                        
                        // If Response is null but we have direct properties, create Response object
                        if (result != null && result.Response == null && 
                            (result.InvoiceNumber != null || result.VatNumber != null || result.TotalIncludingTax.HasValue))
                        {
                            // Try to parse as direct HeaderInfoResponseData structure
                            var directData = JsonSerializer.Deserialize<HeaderInfoResponseData>(
                                responseContent,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                            );
                            if (directData != null)
                            {
                                result.Response = directData;
                            }
                            else
                            {
                                result.Response = new HeaderInfoResponseData
                                {
                                    InvoiceNumber = result.InvoiceNumber,
                                    VatNumber = result.VatNumber,
                                    TotalIncludingTax = result.TotalIncludingTax,
                                    TotalTaxAmount = result.TotalTaxAmount,
                                    TotalExcludingTax = result.TotalExcludingTax,
                                    InvoiceDate = result.InvoiceDate,
                                    VatPercentages = result.VatPercentages,
                                    BankNumberIban = result.BankNumberIban,
                                    Emails = result.Emails,
                                    ProjectNumber = result.ProjectNumber,
                                    PurchaseOrderNumber = result.PurchaseOrderNumber,
                                    DeliveryDate = result.DeliveryDate,
                                    DocumentNumber = result.DocumentNumber,
                                    OrderConfirmationNumber = result.OrderConfirmationNumber,
                                    ChamberOfCommerceNumber = result.ChamberOfCommerceNumber,
                                    VatAmounts = result.VatAmounts
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Could not parse header-info response: {responseContent}");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling header-info endpoint");
                return null;
            }
        }

        /// <summary>
        /// Calls /stage/pps endpoint to get table structure (header and words)
        /// </summary>
        private async Task<PpsResponse?> GetPpsDataAsync(string baseEndpoint, string filePath)
        {
            try
            {
                var endpoint = $"{baseEndpoint.TrimEnd('/')}/stage/pps";
                _logger.LogInformation($"Calling PPS endpoint: {endpoint}");

                var fileBytes = await File.ReadAllBytesAsync(filePath);
                var fileName = Path.GetFileName(filePath);
                
                using var content = new MultipartFormDataContent();
                content.Add(new ByteArrayContent(fileBytes), "file", fileName);

                // Optional: Add exclusions if needed (currently disabled in Postman)
                // var exclusions = JsonSerializer.Serialize(new { description = true });
                // content.Add(new StringContent(exclusions), "exclusions");

                // Create request with API key if configured
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = content
                };

                var apiKey = _configuration["AI:ApiKey"];
                if (!string.IsNullOrEmpty(apiKey))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
                }

                // Use HttpClientFactory to get a client (handles disposal properly)
                using var httpClient = GetHttpClient();
                using var response = await httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"   ❌ PPS API error: {response.StatusCode} - {responseContent}");
                    return null;
                }

                _logger.LogInformation($"   ✅ PPS API response received (Status: {response.StatusCode})");
                _logger.LogInformation($"   📄 Response preview (first 500 chars): {responseContent.Substring(0, Math.Min(500, responseContent.Length))}...");

                // Try to parse response - it might be wrapped in "response" object or be direct
                PpsResponse? result = null;
                try
                {
                    // First try to parse as wrapped structure
                    var wrappedResult = JsonSerializer.Deserialize<Dictionary<string, object>>(
                        responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    if (wrappedResult != null && wrappedResult.ContainsKey("response"))
                    {
                        // Wrapped in "response" key
                        _logger.LogInformation($"   📦 PPS response is wrapped in 'response' key");
                        var responseData = JsonSerializer.Serialize(wrappedResult["response"]);
                        var responseObj = JsonSerializer.Deserialize<PpsResponseData>(
                            responseData,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );
                        result = new PpsResponse { Response = responseObj };
                    }
                    else if (wrappedResult != null && (wrappedResult.ContainsKey("header") || wrappedResult.ContainsKey("words") || wrappedResult.ContainsKey("is_ocr")))
                    {
                        // Direct structure with header/words/is_ocr - parse as PpsResponseData directly
                        _logger.LogInformation($"   📦 PPS response is direct structure (has header/words/is_ocr)");
                        var responseObj = JsonSerializer.Deserialize<PpsResponseData>(
                            responseContent,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );
                        result = new PpsResponse { Response = responseObj };
                    }
                    else
                    {
                        // Try parsing as PpsResponse (might have Response wrapper)
                        _logger.LogInformation($"   📦 PPS response - trying PpsResponse structure");
                        result = JsonSerializer.Deserialize<PpsResponse>(
                            responseContent,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );
                    }

                    if (result?.Response != null)
                    {
                        _logger.LogInformation($"   ✅ PPS data parsed: Header={result.Response.Header?.Count ?? 0}, Words={result.Response.Words?.Count ?? 0}, IsOcr={result.Response.IsOcr}");
                    }
                    else
                    {
                        _logger.LogWarning($"   ⚠️ PPS data parsed but Response is null");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"   ❌ Failed to parse PPS response: {responseContent}");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling PPS endpoint");
                return null;
            }
        }

        /// <summary>
        /// Transforms AI API responses into InvoiceExtractionResult format
        /// </summary>
        private InvoiceExtractionResult TransformToInvoiceExtractionResult(
            HeaderInfoResponse? headerInfo, 
            PpsResponse? ppsData)
        {
            var result = new InvoiceExtractionResult();

            // Extract invoice metadata from header-info
            var headerData = headerInfo?.Response ?? (headerInfo != null ? new HeaderInfoResponseData
            {
                InvoiceNumber = headerInfo.InvoiceNumber,
                VatNumber = headerInfo.VatNumber,
                TotalIncludingTax = headerInfo.TotalIncludingTax,
                TotalTaxAmount = headerInfo.TotalTaxAmount,
                TotalExcludingTax = headerInfo.TotalExcludingTax,
                InvoiceDate = headerInfo.InvoiceDate,
                VatPercentages = headerInfo.VatPercentages,
                BankNumberIban = headerInfo.BankNumberIban,
                Emails = headerInfo.Emails
            } : null);

            if (headerData != null)
            {
                // Extract invoice metadata with all header-info fields
                result.Metadata = new InvoiceMetadata
                {
                    InvoiceNumber = headerData.InvoiceNumber?.FirstOrDefault(),
                    TotalAmount = headerData.TotalIncludingTax,
                    TotalExcludingTax = headerData.TotalExcludingTax,
                    TotalTaxAmount = headerData.TotalTaxAmount,
                    Currency = "EUR", // Default, could be extracted if available
                    VatNumber = headerData.VatNumber?.FirstOrDefault() ?? headerData.Vat,
                    VatPercentages = headerData.VatPercentages,
                    VatAmounts = headerData.VatAmounts,
                    BankNumberIban = headerData.BankNumberIban?.FirstOrDefault() ?? headerData.Iban,
                    ProjectNumber = headerData.ProjectNumber,
                    PurchaseOrderNumber = headerData.PurchaseOrderNumber,
                    DocumentNumber = headerData.DocumentNumber,
                    OrderConfirmationNumber = headerData.OrderConfirmationNumber,
                    ChamberOfCommerceNumber = headerData.ChamberOfCommerceNumber,
                    HeaderInfoData = headerData // Store complete header-info data for reference
                };

                // Try to parse invoice date
                if (headerData.InvoiceDate != null && headerData.InvoiceDate.Any())
                {
                    var dateStr = headerData.InvoiceDate.FirstOrDefault();
                    if (!string.IsNullOrEmpty(dateStr))
                    {
                        // Try parsing date in multiple formats
                        if (DateTime.TryParseExact(dateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedDate))
                        {
                            result.Metadata.InvoiceDate = parsedDate;
                        }
                        else if (DateTime.TryParseExact(dateStr, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedDate2))
                        {
                            result.Metadata.InvoiceDate = parsedDate2;
                        }
                        else if (DateTime.TryParse(dateStr, out var parsedDate3))
                        {
                            result.Metadata.InvoiceDate = parsedDate3;
                        }
                    }
                }

                // Try to parse delivery date
                if (!string.IsNullOrEmpty(headerData.DeliveryDate))
                {
                    if (DateTime.TryParseExact(headerData.DeliveryDate, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedDeliveryDate))
                    {
                        result.Metadata.DeliveryDate = parsedDeliveryDate;
                    }
                    else if (DateTime.TryParseExact(headerData.DeliveryDate, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedDeliveryDate2))
                    {
                        result.Metadata.DeliveryDate = parsedDeliveryDate2;
                    }
                    else if (DateTime.TryParse(headerData.DeliveryDate, out var parsedDeliveryDate3))
                    {
                        result.Metadata.DeliveryDate = parsedDeliveryDate3;
                    }
                }

                // Map sender info from header-info
                result.Sender = new SenderInfo
                {
                    TaxId = headerData.VatNumber?.FirstOrDefault() ?? headerData.Vat,
                    Iban = headerData.BankNumberIban?.FirstOrDefault() ?? headerData.Iban,
                    Email = headerData.Emails?.FirstOrDefault() ?? headerData.Email
                };

                result.Receiver = new ReceiverInfo
                {
                    // Receiver info might need to be extracted differently
                };
            }

            // Transform PPS data (header + words) into rows/columns structure
            if (ppsData?.Response != null)
            {
                var pps = ppsData.Response;
                
                // Extract column headers
                var columns = new Dictionary<string, string>();
                if (pps.Header != null)
                {
                    foreach (var header in pps.Header)
                    {
                        columns[header.ColIdx.ToString()] = header.Word ?? "";
                    }
                }
                result.Columns = columns;

                // Transform words array into rows structure
                // Group words by row_idx to create invoice rows
                var rowsByRowIdx = pps.Words?
                    .Where(w => w.RowIdx.HasValue)
                    .GroupBy(w => w.RowIdx!.Value) // Use null-forgiving operator since we filtered for HasValue
                    .OrderBy(g => g.Key)
                    .ToList();

                if (rowsByRowIdx != null)
                {
                    var invoiceRows = new List<InvoiceRow>();
                    
                    foreach (var rowGroup in rowsByRowIdx)
                    {
                        var row = new InvoiceRow();
                        var rowWords = rowGroup.OrderBy(w => w.ColIdx ?? 0).ToList();
                        var additionalFields = new Dictionary<string, string>();
                        
                        // Map words to row properties based on column header names
                        foreach (var word in rowWords)
                        {
                            var colIdx = word.ColIdx ?? 0;
                            var wordValue = word.Word ?? "";
                            
                            // Get the header word for this column to identify what it represents
                            var headerWord = pps.Header?.FirstOrDefault(h => h.ColIdx == colIdx)?.Word?.ToLower() ?? "";
                            
                            // Map based on header name (support multiple languages)
                            if (headerWord.Contains("omschrijving") || headerWord.Contains("description") || 
                                headerWord.Contains("beschreibung") || headerWord.Contains("descrizione") ||
                                headerWord.Contains("descripción") || headerWord.Contains("descrição"))
                            {
                                row.Description = wordValue;
                            }
                            else if (headerWord.Contains("aantal") || headerWord.Contains("quantity") || 
                                     headerWord.Contains("menge") || headerWord.Contains("quantità") ||
                                     headerWord.Contains("cantidad") || headerWord.Contains("quantidade"))
                            {
                                row.Quantity = ParseDecimal(wordValue);
                            }
                            else if (headerWord.Contains("prijs") || headerWord.Contains("price") || 
                                     headerWord.Contains("unit") || headerWord.Contains("preis") ||
                                     headerWord.Contains("prezzo") || headerWord.Contains("precio") ||
                                     headerWord.Contains("preço") || headerWord.Contains("prijs_per_stuk") ||
                                     headerWord.Contains("prijs_exc"))
                            {
                                row.UnitPrice = ParseDecimal(wordValue);
                            }
                            else if (headerWord.Contains("bedrag") || headerWord.Contains("total") || 
                                     headerWord.Contains("totaal") || headerWord.Contains("summe") ||
                                     headerWord.Contains("totale") || headerWord.Contains("total") ||
                                     headerWord.Contains("total_exc") || headerWord.Contains("prijs_exc"))
                            {
                                row.Total = ParseDecimal(wordValue);
                            }
                            else if (headerWord.Contains("btw") || headerWord.Contains("vat") || 
                                     headerWord.Contains("tax") || headerWord.Contains("mws") ||
                                     headerWord.Contains("iva") || headerWord.Contains("imposto"))
                            {
                                // Store VAT/Tax rate or amount
                                if (wordValue.Contains("%"))
                                {
                                    // It's a tax rate (e.g., "21%")
                                    row.TaxRate = wordValue;
                                }
                                else
                                {
                                    // It's a tax amount
                                    row.TaxAmount = ParseDecimal(wordValue);
                                }
                            }
                            else
                            {
                                // Fallback: assign by position if header doesn't match known patterns
                                if (string.IsNullOrEmpty(row.Description) && colIdx == 0)
                                {
                                    row.Description = wordValue;
                                }
                                else if (!row.Quantity.HasValue && colIdx == 1)
                                {
                                    row.Quantity = ParseDecimal(wordValue);
                                }
                                else if (!row.UnitPrice.HasValue && colIdx == 2)
                                {
                                    row.UnitPrice = ParseDecimal(wordValue);
                                }
                                else if (!row.Total.HasValue && colIdx >= 2)
                                {
                                    // If it looks like a number/amount, assign to Total
                                    var parsed = ParseDecimal(wordValue);
                                    if (parsed.HasValue)
                                    {
                                        row.Total = parsed;
                                    }
                                }
                            }
                            
                            // Store all column data in additional fields for reference
                            if (!string.IsNullOrEmpty(headerWord))
                            {
                                additionalFields[headerWord] = wordValue;
                            }
                        }
                        
                        // Set additional fields if any were collected
                        if (additionalFields.Any())
                        {
                            row.AdditionalFields = additionalFields;
                        }
                        
                        // Only add row if it has some data
                        if (!string.IsNullOrEmpty(row.Description) || row.Quantity.HasValue || row.UnitPrice.HasValue || row.Total.HasValue)
                        {
                            invoiceRows.Add(row);
                        }
                    }
                    
                    result.Rows = invoiceRows;
                    _logger.LogInformation($"   Created {invoiceRows.Count} invoice rows from PPS data");
                }

                // Store raw PPS data for reference
                result.PpsData = pps;
                _logger.LogInformation($"   ✅ PPS data stored: Header count={pps.Header?.Count ?? 0}, Words count={pps.Words?.Count ?? 0}, IsOcr={pps.IsOcr}");
            }
            else
            {
                _logger.LogWarning("   ⚠️ No PPS data received from API");
            }

            // Log final extraction result summary
            _logger.LogInformation($"   📊 Extraction summary - InvoiceNumber: {result.Metadata?.InvoiceNumber ?? "N/A"}, TotalAmount: {result.Metadata?.TotalAmount ?? 0}, Rows: {result.Rows?.Count ?? 0}, HasPpsData: {result.PpsData != null}");

            return result;
        }

        /// <summary>
        /// Helper to parse decimal values (handles European format with comma and currency symbols)
        /// </summary>
        private decimal? ParseDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            // Remove currency symbols (€, $, £, etc.) and whitespace
            var cleaned = value.Trim()
                .Replace("€", "")
                .Replace("$", "")
                .Replace("£", "")
                .Replace("¥", "")
                .Replace(" ", "")
                .Trim();

            // Handle European format: comma as decimal separator, dot as thousands separator
            // Example: "€ 209,00" or "1.234,56"
            var normalizedValue = cleaned;
            
            // Check if it uses European format (comma as decimal separator)
            if (cleaned.Contains(",") && !cleaned.Contains("."))
            {
                // Pure European format: "209,00"
                normalizedValue = cleaned.Replace(",", ".");
            }
            else if (cleaned.Contains(",") && cleaned.Contains("."))
            {
                // Mixed format: determine which is decimal separator
                var lastComma = cleaned.LastIndexOf(",");
                var lastDot = cleaned.LastIndexOf(".");
                
                if (lastComma > lastDot)
                {
                    // Comma is decimal separator: "1.234,56"
                    normalizedValue = cleaned.Replace(".", "").Replace(",", ".");
                }
                else
                {
                    // Dot is decimal separator: "1,234.56"
                    normalizedValue = cleaned.Replace(",", "");
                }
            }
            else if (cleaned.Contains("."))
            {
                // US format: "209.00" or "1,234.56"
                normalizedValue = cleaned.Replace(",", "");
            }
            
            // Try parsing with invariant culture
            if (decimal.TryParse(normalizedValue, System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out var result))
            {
                return result;
            }

            return null;
        }
    }

    // DTOs for AI API Request/Response

    /// <summary>
    /// Response from /stage/header-info endpoint
    /// </summary>
    public class HeaderInfoResponse
    {
        public HeaderInfoResponseData? Response { get; set; }
        // Also support direct structure (if not wrapped in "response")
        public List<string>? InvoiceNumber { get; set; }
        public List<string>? VatNumber { get; set; }
        public decimal? TotalIncludingTax { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? TotalExcludingTax { get; set; }
        public List<string>? InvoiceDate { get; set; }
        public decimal? VatPercentages { get; set; }
        public List<string>? BankNumberIban { get; set; }
        public List<string>? Emails { get; set; }
        
        // Additional fields from header-info API
        public string? ProjectNumber { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public string? DeliveryDate { get; set; }
        public string? DocumentNumber { get; set; }
        public string? OrderConfirmationNumber { get; set; }
        public string? ChamberOfCommerceNumber { get; set; }
        public Dictionary<string, decimal>? VatAmounts { get; set; }
    }

    public class HeaderInfoResponseData
    {
        public List<string>? InvoiceNumber { get; set; }
        public List<string>? VatNumber { get; set; }
        public decimal? TotalIncludingTax { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? TotalExcludingTax { get; set; }
        public List<string>? InvoiceDate { get; set; }
        public decimal? VatPercentages { get; set; }
        public List<string>? BankNumberIban { get; set; }
        public List<string>? Emails { get; set; }
        
        // Additional fields from header-info API
        public string? ProjectNumber { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public string? DeliveryDate { get; set; }
        public string? DocumentNumber { get; set; }
        public string? OrderConfirmationNumber { get; set; }
        public string? ChamberOfCommerceNumber { get; set; }
        public Dictionary<string, decimal>? VatAmounts { get; set; } // e.g., {"vat_21": 20.7, "vat_9": 0}
        
        // Legacy fields for backward compatibility
        public string? Iban { get; set; }
        public string? Vat { get; set; }
        public string? Email { get; set; }
    }

    /// <summary>
    /// Response from /stage/pps endpoint
    /// </summary>
    public class PpsResponse
    {
        public PpsResponseData? Response { get; set; }
    }

    public class PpsResponseData
    {
        public bool IsOcr { get; set; }
        public List<HeaderItem>? Header { get; set; }
        public List<WordItem>? Words { get; set; }
    }

    public class HeaderItem
    {
        public int Idx { get; set; }
        public string? Word { get; set; }
        public int ColIdx { get; set; }
    }

    public class WordItem
    {
        public int Idx { get; set; }
        public string? Word { get; set; }
        public int? ColIdx { get; set; }
        public int? RowIdx { get; set; }
    }

    /// <summary>
    /// Final extraction result combining data from both endpoints
    /// </summary>
    public class InvoiceExtractionResult
    {
        public SenderInfo? Sender { get; set; }
        public ReceiverInfo? Receiver { get; set; }
        public List<InvoiceRow>? Rows { get; set; }
        public Dictionary<string, string>? Columns { get; set; }
        public InvoiceMetadata? Metadata { get; set; }
        public PpsResponseData? PpsData { get; set; } // Store raw PPS data for reference
    }

    public class SenderInfo
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? TaxId { get; set; }
        public string? Iban { get; set; }
    }

    public class ReceiverInfo
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? TaxId { get; set; }
    }

    public class InvoiceRow
    {
        public string? Description { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Total { get; set; }
        public string? TaxRate { get; set; } // Store VAT/Tax rate (e.g., "21%")
        public decimal? TaxAmount { get; set; } // Store VAT/Tax amount if available
        public Dictionary<string, string>? AdditionalFields { get; set; } // Store any other column data
    }

    public class InvoiceMetadata
    {
        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? TotalAmount { get; set; } // total_including_tax
        public decimal? TotalExcludingTax { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public string? Currency { get; set; }
        
        // VAT Information
        public string? VatNumber { get; set; } // First VAT number from list
        public decimal? VatPercentages { get; set; }
        public Dictionary<string, decimal>? VatAmounts { get; set; } // vat_amounts object
        
        // Bank Information
        public string? BankNumberIban { get; set; } // First IBAN from list
        
        // Additional Invoice Fields
        public string? ProjectNumber { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? DocumentNumber { get; set; }
        public string? OrderConfirmationNumber { get; set; }
        public string? ChamberOfCommerceNumber { get; set; }
        
        // Store complete header-info response for reference
        public HeaderInfoResponseData? HeaderInfoData { get; set; }
    }
}

