using System.Net.Http.Json;
using System.Text.Json;

namespace LocalAiDemo.Services;

public class OllamaService
{
    private readonly HttpClient _client;
    private readonly string _model;

    public OllamaService(HttpClient client,
        IConfiguration configuration)
    {
        _client = client;
        _model = configuration["Ollama:Model"]
            ?? "qwen3.5:4b";
    }

    public async Task<string> AskAsync(
        string question, CancellationToken ct)
    {
        var request = new
        {
            model = _model,
            stream = false,
            think = false,
            messages = new[]
            {
                new { role = "system", content =
                    "You are a beginner-friendly tutor. "
                    + "Be concise and admit uncertainty." },
                new { role = "user", content = question }
            },
            options = new { num_predict = 500 }
        };

        using var response = await _client
            .PostAsJsonAsync("api/chat", request, ct);
        response.EnsureSuccessStatusCode();

        using var json = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(ct),
            cancellationToken: ct);

        var answer = json.RootElement
            .GetProperty("message")
            .GetProperty("content").GetString();

        return string.IsNullOrWhiteSpace(answer)
            ? "The model returned no text. Try again."
            : answer;
    }
}
