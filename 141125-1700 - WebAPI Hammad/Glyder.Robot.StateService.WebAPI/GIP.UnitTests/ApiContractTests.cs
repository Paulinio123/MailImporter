using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace GIP.UnitTests;

public class ApiContractTests
{
    [Fact]
    public async Task LegacyAuthenticate_AndUsersList_Contract()
    {
        var baseUrl = OptionalEnv("API_BASE_URL");
        var username = OptionalEnv("LEGACY_USERNAME");
        var password = OptionalEnv("LEGACY_PASSWORD");

        if (string.IsNullOrWhiteSpace(baseUrl) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        using var client = CreateClient(baseUrl, useCookies: false);

        var loginResponse = await client.PostAsJsonAsync("/api/Users/authenticate", new
        {
            username,
            password
        });

        Assert.True(loginResponse.IsSuccessStatusCode, $"Legacy login failed: {(int)loginResponse.StatusCode} {await loginResponse.Content.ReadAsStringAsync()}");

        var loginJson = await ParseJson(loginResponse);
        AssertHasProperty(loginJson, "id");
        AssertHasProperty(loginJson, "username");
        AssertHasProperty(loginJson, "token");

        var token = loginJson.GetProperty("token").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));

        using var usersRequest = new HttpRequestMessage(HttpMethod.Get, "/api/Users");
        usersRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var usersResponse = await client.SendAsync(usersRequest);
        Assert.True(usersResponse.IsSuccessStatusCode, $"GET /api/Users failed: {(int)usersResponse.StatusCode} {await usersResponse.Content.ReadAsStringAsync()}");

        var usersJson = await ParseJson(usersResponse);
        Assert.Equal(JsonValueKind.Array, usersJson.ValueKind);
    }

    [Fact]
    public async Task CompanyLogin_AndMe_Contract()
    {
        var baseUrl = OptionalEnv("API_BASE_URL");
        var companyEmail = OptionalEnv("COMPANY_EMAIL");
        var companyPassword = OptionalEnv("COMPANY_PASSWORD");

        if (string.IsNullOrWhiteSpace(baseUrl) ||
            string.IsNullOrWhiteSpace(companyEmail) ||
            string.IsNullOrWhiteSpace(companyPassword))
        {
            return;
        }

        using var client = CreateClient(baseUrl, useCookies: true);

        var loginResponse = await client.PostAsJsonAsync("/api/Auth/login", new
        {
            email = companyEmail,
            password = companyPassword
        });

        Assert.True(loginResponse.IsSuccessStatusCode, $"Company login failed: {(int)loginResponse.StatusCode} {await loginResponse.Content.ReadAsStringAsync()}");

        var loginJson = await ParseJson(loginResponse);
        if (loginJson.TryGetProperty("requiresTwoFactor", out var requires2Fa) && requires2Fa.ValueKind == JsonValueKind.True)
            return;

        AssertHasProperty(loginJson, "message");
        AssertHasProperty(loginJson, "userId");
        AssertHasProperty(loginJson, "isSuperAdmin");

        var meResponse = await client.GetAsync("/api/Auth/me");
        Assert.True(meResponse.IsSuccessStatusCode, $"GET /api/Auth/me failed: {(int)meResponse.StatusCode} {await meResponse.Content.ReadAsStringAsync()}");

        var meJson = await ParseJson(meResponse);
        AssertHasProperty(meJson, "userId");
        AssertHasProperty(meJson, "email");
        AssertHasProperty(meJson, "name");
        AssertHasProperty(meJson, "isSuperAdmin");
        AssertHasProperty(meJson, "twoFactorEnabled");
    }

    private static HttpClient CreateClient(string baseUrl, bool useCookies)
    {
        var handler = new HttpClientHandler
        {
            UseCookies = useCookies,
            CookieContainer = useCookies ? new CookieContainer() : null,
            ServerCertificateCustomValidationCallback = static (_, _, _, _) => true
        };

        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/'))
        };

        return client;
    }

    private static string OptionalEnv(string key) =>
        Environment.GetEnvironmentVariable(key) ?? string.Empty;

    private static async Task<JsonElement> ParseJson(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        return doc.RootElement.Clone();
    }

    private static void AssertHasProperty(JsonElement element, string propertyName)
    {
        Assert.True(
            element.TryGetProperty(propertyName, out _),
            $"Expected property '{propertyName}' not found in JSON: {element}");
    }
}

