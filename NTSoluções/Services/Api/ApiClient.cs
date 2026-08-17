using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace NTSoluções.Services.Api;

internal static class ApiClient
{
    private static readonly HttpClient _http = new HttpClient();

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    static ApiClient()
    {
        _http.DefaultRequestHeaders.Accept.Clear();
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        ConfigureBaseAddress();
        RestoreBearerToken();
    }

    public static HttpClient Http => _http;

    private static void ConfigureBaseAddress()
    {
        string apiBaseUrl = Properties.Settings.Default.ApiBaseUrl;

        if (string.IsNullOrWhiteSpace(apiBaseUrl))
        {
            apiBaseUrl = "https://localhost:PORTA_DA_SUA_API/";
        }

        if (!apiBaseUrl.EndsWith("/"))
            apiBaseUrl += "/";

        _http.BaseAddress = new Uri(apiBaseUrl);
    }

    private static void RestoreBearerToken()
    {
        string token = Properties.Settings.Default.AuthToken;

        if (!string.IsNullOrWhiteSpace(token))
            SetBearerToken(token);
    }

    public static void SetBearerToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            ClearBearerToken();
            return;
        }

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public static void ClearBearerToken()
    {
        _http.DefaultRequestHeaders.Authorization = null;
    }

    public static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        string body = await response.Content.ReadAsStringAsync();

        try
        {
            var apiError = JsonSerializer.Deserialize<ApiErrorResponse>(
                body,
                JsonOptions);

            if (apiError != null &&
                !string.IsNullOrWhiteSpace(apiError.Message))
            {
                throw new Exception(apiError.Message);
            }
        }
        catch (JsonException)
        {
            // O corpo não era um erro JSON padronizado.
        }

        throw new HttpRequestException(
            $"Erro na API: {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
    }

    public static async Task<HttpResponseMessage> PatchAsJsonAsync<T>(
        string url,
        T body)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = JsonContent.Create(body, options: JsonOptions)
        };

        return await _http.SendAsync(request);
    }

    public static string BuildUrl(
        string baseUrl,
        params (string Key, string? Value)[] query)
    {
        var valid = query
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .ToList();

        if (!valid.Any())
            return baseUrl;

        var sb = new StringBuilder();
        sb.Append(baseUrl);
        sb.Append('?');

        for (int i = 0; i < valid.Count; i++)
        {
            if (i > 0)
                sb.Append('&');

            sb.Append(Uri.EscapeDataString(valid[i].Key));
            sb.Append('=');
            sb.Append(Uri.EscapeDataString(valid[i].Value!));
        }

        return sb.ToString();
    }

    public static string BuildRepeatedUrl<T>(
        string baseUrl,
        string key,
        IEnumerable<T> values)
    {
        var list = values?
            .Where(x => x != null)
            .Select(x => x!.ToString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList() ?? new List<string>();

        if (!list.Any())
            return baseUrl;

        var sb = new StringBuilder();
        sb.Append(baseUrl);
        sb.Append('?');

        for (int i = 0; i < list.Count; i++)
        {
            if (i > 0)
                sb.Append('&');

            sb.Append(Uri.EscapeDataString(key));
            sb.Append('=');
            sb.Append(Uri.EscapeDataString(list[i]!));
        }

        return sb.ToString();
    }

    private class ApiErrorResponse
    {
        public string Code { get; set; } = "";
        public string Message { get; set; } = "";
        public string? Details { get; set; }
    }
}