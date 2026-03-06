using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ApiFramework.Core;

public class ApiClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly SessionManager? _session;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public ApiClient(string baseUrl, SessionManager? session = null)
    {
        _session = session;
        _http = new HttpClient { BaseAddress = new Uri(baseUrl.TrimEnd('/') + '/') };
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    private void ApplyAuth(HttpRequestMessage request)
    {
        var token = _session?.Token;
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"{(int)response.StatusCode} {response.ReasonPhrase} — {response.RequestMessage?.RequestUri}\nBody: {body}",
                inner: null,
                response.StatusCode);
        return JsonSerializer.Deserialize<T>(body, JsonOptions)
               ?? throw new InvalidOperationException("Empty or null response body.");
    }

    private static StringContent ToJson<T>(T body)
    {
        var json = JsonSerializer.Serialize(body, JsonOptions);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    public async Task<(T Body, System.Net.HttpStatusCode StatusCode)> GetWithStatusAsync<T>(string endpoint)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        ApplyAuth(request);

        Console.WriteLine($"[GET] {_http.BaseAddress}{endpoint}");
        var response = await _http.SendAsync(request);
        Console.WriteLine($"  -> {(int)response.StatusCode} {response.StatusCode}");

        return (await DeserializeAsync<T>(response), response.StatusCode);
    }

    public async Task<(TResponse Body, System.Net.HttpStatusCode StatusCode)>
        PostWithStatusAsync<TRequest, TResponse>(string endpoint, TRequest body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = ToJson(body)
        };
        ApplyAuth(request);

        Console.WriteLine($"[POST] {_http.BaseAddress}{endpoint}");
        Console.WriteLine($"  Body: {JsonSerializer.Serialize(body, JsonOptions)}");
        var response = await _http.SendAsync(request);
        Console.WriteLine($"  -> {(int)response.StatusCode} {response.StatusCode}");

        return (await DeserializeAsync<TResponse>(response), response.StatusCode);
    }

    public async Task<(TResponse Body, System.Net.HttpStatusCode StatusCode)>
        PatchWithStatusAsync<TRequest, TResponse>(string endpoint, TRequest body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, endpoint)
        {
            Content = ToJson(body)
        };
        ApplyAuth(request);

        Console.WriteLine($"[PATCH] {_http.BaseAddress}{endpoint}");
        Console.WriteLine($"  Body: {JsonSerializer.Serialize(body, JsonOptions)}");
        var response = await _http.SendAsync(request);
        Console.WriteLine($"  -> {(int)response.StatusCode} {response.StatusCode}");

        return (await DeserializeAsync<TResponse>(response), response.StatusCode);
    }

    public async Task<System.Net.HttpStatusCode> DeleteAsync(string endpoint)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, endpoint);
        ApplyAuth(request);

        Console.WriteLine($"[DELETE] {_http.BaseAddress}{endpoint}");
        var response = await _http.SendAsync(request);
        Console.WriteLine($"  -> {(int)response.StatusCode} {response.StatusCode}");

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"{(int)response.StatusCode} {response.ReasonPhrase} — {response.RequestMessage?.RequestUri}\nBody: {body}",
                inner: null,
                response.StatusCode);
        }

        return response.StatusCode;
    }

    public void Dispose() => _http.Dispose();
}