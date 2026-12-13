using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using TestApplication.Wpf.Models;

namespace TestApplication.Wpf.Services;

public class ApiClient
{
    private const string BaseUrl = "http://localhost:5080";
    private static readonly HttpClient Http = new();

    public async Task<List<User>> GetUsersAsync()
    {
        var users = await Http.GetFromJsonAsync<List<User>>($"{BaseUrl}/api/users");
        return users ?? [];
    }

    public async Task<(bool Ok, string? Error)> CreateUserAsync(CreateUserRequest req)
    {
        var resp = await Http.PostAsJsonAsync($"{BaseUrl}/api/users", req);
        if (resp.IsSuccessStatusCode) return (true, null);

        var body = await resp.Content.ReadAsStringAsync();
        return (false, ExtractErrorMessage(body));
    }

    private static string ExtractErrorMessage(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.TryGetProperty("errors", out var errors))
            {
                var messages = errors.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray().Select(v => v.GetString()))
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToArray();
                if (messages.Length > 0) return string.Join(" ", messages);
            }
            if (root.TryGetProperty("detail", out var detail))
                return detail.GetString() ?? body;
            if (root.TryGetProperty("title", out var title))
                return title.GetString() ?? body;
            return body;
        }
        catch { return body; }
    }
}
