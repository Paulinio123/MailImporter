using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using GIP.Core.Services;
using System.Text.Json;

namespace GIP.Core.Services
{
    public class OutlookWebhookService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OutlookWebhookService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public OutlookWebhookService(IServiceProvider serviceProvider, ILogger<OutlookWebhookService> logger, IHttpClientFactory httpClientFactory)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetHttpClient()
        {
            // Use the named HttpClient configured for OutlookWebhookService
            return _httpClientFactory.CreateClient(nameof(OutlookWebhookService));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("✅ Outlook Webhook Service started. Renewal loop running...");

            await Task.Delay(8000, stoppingToken); // wait for app boot

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<OutlookEmailService>();

                    var users = OutlookEmailService.GetAllStoredUsers().ToList();
                    _logger.LogInformation($"👥 Found {users.Count} users for subscription renewal.");

                    foreach (var user in users)
                    {
                        try
                        {
                            var creds = emailService.GetCredentialsForUser(user);
                            var token = await emailService.GetAccessTokenAsync(creds);

                            // 🔹 Only renew subscriptions in background
                            await RenewExpiringSubscriptionsAsync(token);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"❌ Subscription renewal failed for {user}: {ex.Message}");
                        }
                    }

                    _logger.LogInformation("💤 Sleeping for 55 minutes...");
                    await Task.Delay(TimeSpan.FromMinutes(55), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"💥 Service loop error: {ex.Message}");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }

        // ✅ Create or update subscription immediately
        public async Task CreateOrUpdateSubscriptionAsync(string token, string userEmail)
        {
            var callbackUrl = "https://localhost:5271/api/outlook/webhook"; // 👈 apna ngrok URL

            // Step 1: Fetch existing subscriptions
            var existingReq = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/subscriptions");
            existingReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var existingRes = await GetHttpClient().SendAsync(existingReq);
            var existingJson = await existingRes.Content.ReadAsStringAsync();

            if (existingRes.IsSuccessStatusCode)
            {
                var doc = JsonDocument.Parse(existingJson);
                var existingSubs = doc.RootElement.GetProperty("value")
                    .EnumerateArray()
                    .Where(s => s.GetProperty("resource").GetString().Contains(userEmail))
                    .ToList();

                if (existingSubs.Any())
                {
                    foreach (var sub in existingSubs)
                    {
                        var id = sub.GetProperty("id").GetString();
                        var expiration = sub.GetProperty("expirationDateTime").GetDateTime();
                        var currentUrl = sub.GetProperty("notificationUrl").GetString();

                        // 🔁 Renew if expiring in 24 hours
                        if (expiration < DateTime.UtcNow.AddHours(24))
                        {
                            var renewPayload = new { expirationDateTime = DateTime.UtcNow.AddMinutes(4000).ToString("o") };
                            var patchReq = new HttpRequestMessage(new HttpMethod("PATCH"), $"https://graph.microsoft.com/v1.0/subscriptions/{id}");
                            patchReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                            patchReq.Content = new StringContent(JsonSerializer.Serialize(renewPayload));
                            patchReq.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                            var patchRes = await GetHttpClient().SendAsync(patchReq);
                            if (patchRes.IsSuccessStatusCode)
                                _logger.LogInformation($"♻️ Subscription renewed for {userEmail} (ID: {id})");
                            else
                                _logger.LogWarning($"⚠️ Renewal failed for {userEmail}: {await patchRes.Content.ReadAsStringAsync()}");
                        }

                        // 🔁 Recreate if webhook URL changed
                        if (currentUrl != callbackUrl)
                        {
                            await GetHttpClient().DeleteAsync($"https://graph.microsoft.com/v1.0/subscriptions/{id}");
                            _logger.LogInformation($"🗑️ Old subscription deleted for {userEmail} due to URL change.");
                        }
                        else
                        {
                            _logger.LogInformation($"🔁 Existing subscription valid for {userEmail}, skipping creation.");
                            return;
                        }
                    }
                }
            }

            // Step 2: Create new subscription if none exist or deleted
            var payload = new
            {
                changeType = "created",
                notificationUrl = callbackUrl,
                resource = $"users/{userEmail}/messages",
                expirationDateTime = DateTime.UtcNow.AddMinutes(4000).ToString("o"),
                clientState = userEmail
            };

            var req = new HttpRequestMessage(HttpMethod.Post, "https://graph.microsoft.com/v1.0/subscriptions");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            req.Content = new StringContent(JsonSerializer.Serialize(payload));
            req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var res = await GetHttpClient().SendAsync(req);
            if (res.IsSuccessStatusCode)
                _logger.LogInformation($"✅ Subscription created for {userEmail}");
            else
                _logger.LogWarning($"⚠️ Subscription creation failed for {userEmail}: {await res.Content.ReadAsStringAsync()}");
        }

        // ✅ Renewal method
        private async Task RenewExpiringSubscriptionsAsync(string token)
        {
            try
            {
                var getReq = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/subscriptions");
                getReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var res = await GetHttpClient().SendAsync(getReq);
                var json = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"⚠️ Failed to fetch subscriptions for renewal: {res.StatusCode}");
                    return;
                }

                using var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty("value", out var subs)) return;

                foreach (var sub in subs.EnumerateArray())
                {
                    var id = sub.GetProperty("id").GetString();
                    var expiration = sub.GetProperty("expirationDateTime").GetDateTime();
                    var clientState = sub.GetProperty("clientState").GetString();

                    if (expiration < DateTime.UtcNow.AddHours(24))
                    {
                        var renewPayload = new { expirationDateTime = DateTime.UtcNow.AddMinutes(4000).ToString("o") };
                        var patchReq = new HttpRequestMessage(new HttpMethod("PATCH"), $"https://graph.microsoft.com/v1.0/subscriptions/{id}");
                        patchReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        patchReq.Content = new StringContent(JsonSerializer.Serialize(renewPayload));
                        patchReq.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                        var patchRes = await GetHttpClient().SendAsync(patchReq);
                        if (patchRes.IsSuccessStatusCode)
                            _logger.LogInformation($"♻️ Subscription renewed for {clientState} (ID: {id})");
                        else
                            _logger.LogWarning($"⚠️ Renewal failed for {clientState}: {await patchRes.Content.ReadAsStringAsync()}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"💥 Renewal check failed: {ex.Message}");
            }
        }
    }
}


//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using System.Net.Http.Headers;
//using System.Text.Json;
//using GIP.Core.Services;



//namespace GIP.Core.Services
//{
//    public class OutlookWebhookService : BackgroundService
//    {
//        private readonly IServiceProvider _serviceProvider;
//        private readonly ILogger<OutlookWebhookService> _logger;
//        private readonly HttpClient _httpClient;


//        public OutlookWebhookService(IServiceProvider serviceProvider, ILogger<OutlookWebhookService> logger, HttpClient httpClient)
//        {
//            _serviceProvider = serviceProvider;
//            _logger = logger;
//            _httpClient = httpClient;


//        }
//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            _logger.LogInformation("✅ Outlook Webhook Service started. Auto subscription at startup...");

//            await Task.Delay(8000, stoppingToken); // wait for app boot

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    using var scope = _serviceProvider.CreateScope();
//                    var emailService = scope.ServiceProvider.GetRequiredService<OutlookEmailService>();

//                    var users = OutlookEmailService.GetAllStoredUsers().ToList();
//                    _logger.LogInformation($"👥 Found {users.Count} users for subscription.");

//                    foreach (var user in users)
//                    {
//                        try
//                        {
//                            var creds = emailService.GetCredentialsForUser(user);
//                            var token = await emailService.GetAccessTokenAsync(creds);

//                            // ✅ Subscribe to all new messages (no folder restriction)
//                            //await CreateSubscriptionAsync(token, user);
//                            //await Task.Delay(1500, stoppingToken);
//                            await RenewExpiringSubscriptionsAsync(token);

//                        }
//                        catch (Exception ex)
//                        {
//                            _logger.LogError($"❌ Subscription failed for {user}: {ex.Message}");
//                        }
//                    }

//                    _logger.LogInformation("💤 Sleeping for 55 minutes...");
//                    await Task.Delay(TimeSpan.FromMinutes(55), stoppingToken);
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError($"💥 Service loop error: {ex.Message}");
//                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
//                }
//            }
//        }
//        //public async Task CreateSubscriptionAsync(string token, string userEmail)
//        //{
//        //    var callbackUrl = "https://67562bd7f740.ngrok-free.app/api/outlook/webhook"; // 👈 apna ngrok URL yahan rakho

//        //    // 🔹 Step 1: Pehle check karo ke already koi subscription exist to nahi karti
//        //    var existingReq = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/subscriptions");
//        //    existingReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

//        //    var existingRes = await _httpClient.SendAsync(existingReq);
//        //    var existingJson = await existingRes.Content.ReadAsStringAsync();

//        //    if (existingRes.IsSuccessStatusCode)
//        //    {
//        //        var doc = JsonDocument.Parse(existingJson);
//        //        var existingSubs = doc.RootElement.GetProperty("value")
//        //            .EnumerateArray()
//        //            .Where(s => s.GetProperty("resource").GetString().Contains(userEmail))
//        //            .ToList();

//        //        if (existingSubs.Any())
//        //        {
//        //            _logger.LogInformation($"🔁 Subscription already exists for {userEmail}, skipping...");
//        //            return;
//        //        }
//        //    }

//        //    // 🔹 Step 2: Agar existing nahi mili to nayi subscription create karo
//        //    var payload = new
//        //    {
//        //        changeType = "created",
//        //        notificationUrl = callbackUrl,
//        //        resource = $"users/{userEmail}/messages",
//        //        expirationDateTime = DateTime.UtcNow.AddMinutes(4000).ToString("o"),
//        //        clientState = userEmail
//        //    };

//        //    var req = new HttpRequestMessage(HttpMethod.Post, "https://graph.microsoft.com/v1.0/subscriptions");
//        //    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
//        //    req.Content = new StringContent(JsonSerializer.Serialize(payload));
//        //    req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

//        //    var res = await _httpClient.SendAsync(req);
//        //    var content = await res.Content.ReadAsStringAsync();

//        //    if (res.IsSuccessStatusCode)
//        //        _logger.LogInformation($"✅ Subscription created for {userEmail}");
//        //    else
//        //        _logger.LogWarning($"⚠️ Subscription failed for {userEmail} | {content}");
//        //}
//        public async Task CreateOrUpdateSubscriptionAsync(string token, string userEmail)
//        {
//            var callbackUrl = "https://67562bd7f740.ngrok-free.app/api/outlook/webhook"; // 👈 apna ngrok URL

//            // 🔹 Step 1: Fetch existing subscriptions
//            var existingReq = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/subscriptions");
//            existingReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

//            var existingRes = await GetHttpClient().SendAsync(existingReq);
//            var existingJson = await existingRes.Content.ReadAsStringAsync();

//            if (existingRes.IsSuccessStatusCode)
//            {
//                var doc = JsonDocument.Parse(existingJson);
//                var existingSubs = doc.RootElement.GetProperty("value")
//                    .EnumerateArray()
//                    .Where(s => s.GetProperty("resource").GetString().Contains(userEmail))
//                    .ToList();

//                if (existingSubs.Any())
//                {
//                    foreach (var sub in existingSubs)
//                    {
//                        var id = sub.GetProperty("id").GetString();
//                        var expiration = sub.GetProperty("expirationDateTime").GetDateTime();
//                        var currentUrl = sub.GetProperty("notificationUrl").GetString();

//                        // 🔁 Step 2: Renew if expiring in 24 hours
//                        if (expiration < DateTime.UtcNow.AddHours(24))
//                        {
//                            var renewPayload = new { expirationDateTime = DateTime.UtcNow.AddMinutes(4000).ToString("o") };
//                            var patchReq = new HttpRequestMessage(new HttpMethod("PATCH"), $"https://graph.microsoft.com/v1.0/subscriptions/{id}");
//                            patchReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
//                            patchReq.Content = new StringContent(JsonSerializer.Serialize(renewPayload));
//                            patchReq.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

//                            var patchRes = await GetHttpClient().SendAsync(patchReq);
//                            if (patchRes.IsSuccessStatusCode)
//                                _logger.LogInformation($"♻️ Subscription renewed for {userEmail} (ID: {id})");
//                            else
//                                _logger.LogWarning($"⚠️ Renewal failed for {userEmail}: {await patchRes.Content.ReadAsStringAsync()}");
//                        }

//                        // 🔁 Step 3: Recreate if webhook URL changed
//                        if (currentUrl != callbackUrl)
//                        {
//                            await GetHttpClient().DeleteAsync($"https://graph.microsoft.com/v1.0/subscriptions/{id}");
//                            _logger.LogInformation($"🗑️ Old subscription deleted for {userEmail} due to URL change.");
//                        }
//                        else
//                        {
//                            _logger.LogInformation($"🔁 Existing subscription valid for {userEmail}, skipping creation.");
//                            return;
//                        }
//                    }
//                }
//            }

//            // 🔹 Step 4: Create new subscription if none exist or deleted
//                var payload = new
//            {
//            changeType = "created",
//            notificationUrl = callbackUrl,
//            resource = $"users/{userEmail}/messages",
//            expirationDateTime = DateTime.UtcNow.AddMinutes(4000).ToString("o"),
//            clientState = userEmail
//            };

//            var req = new HttpRequestMessage(HttpMethod.Post, "https://graph.microsoft.com/v1.0/subscriptions");
//            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
//            req.Content = new StringContent(JsonSerializer.Serialize(payload));
//            req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

//            var res = await GetHttpClient().SendAsync(req);
//            if (res.IsSuccessStatusCode)
//                _logger.LogInformation($"✅ Subscription created for {userEmail}");
//            else
//                _logger.LogWarning($"⚠️ Subscription creation failed for {userEmail}: {await res.Content.ReadAsStringAsync()}");
//        }


//        // ✅ NEW METHOD: Subscription renewal check and refresh
//        private async Task RenewExpiringSubscriptionsAsync(string token)
//        {
//            try
//            {
//                var getReq = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/subscriptions");
//                getReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

//                var res = await GetHttpClient().SendAsync(getReq);
//                var json = await res.Content.ReadAsStringAsync();

//                if (!res.IsSuccessStatusCode)
//                {
//                    _logger.LogWarning($"⚠️ Failed to fetch subscriptions for renewal: {res.StatusCode}");
//                    return;
//                }

//                using var doc = JsonDocument.Parse(json);
//                if (!doc.RootElement.TryGetProperty("value", out var subs)) return;

//                foreach (var sub in subs.EnumerateArray())
//                {
//                    var id = sub.GetProperty("id").GetString();
//                    var expiration = sub.GetProperty("expirationDateTime").GetDateTime();
//                    var clientState = sub.GetProperty("clientState").GetString();

//                    // 🔁 Renew if expiring within next 24 hours
//                    if (expiration < DateTime.UtcNow.AddHours(24))
//                    {
//                        var renewPayload = new
//                        {
//                            expirationDateTime = DateTime.UtcNow.AddMinutes(4000).ToString("o")
//                        };

//                        var patchReq = new HttpRequestMessage(new HttpMethod("PATCH"), $"https://graph.microsoft.com/v1.0/subscriptions/{id}");
//                        patchReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
//                        patchReq.Content = new StringContent(JsonSerializer.Serialize(renewPayload));
//                        patchReq.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

//                        var patchRes = await _httpClient.SendAsync(patchReq);
//                        var patchJson = await patchRes.Content.ReadAsStringAsync();

//                        if (patchRes.IsSuccessStatusCode)
//                            _logger.LogInformation($"♻️ Subscription renewed for {clientState} (ID: {id})");
//                        else
//                            _logger.LogWarning($"⚠️ Renewal failed for {clientState}: {patchJson}");
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError($"💥 Renewal check failed: {ex.Message}");
//            }
//        }

//    }
//}


