using System.Net.ServerSentEvents;
using System.Text.Json;

namespace AI_Chat.AI.OpenAI.Chat;

public class OpenAIChatClient(IHttpClientFactory factory) : IAIChatClient
{
    private readonly HttpClient _httpClient = factory.CreateClient("OpenAI");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async IAsyncEnumerable<string> ChatAsync(string message)
    {
        var request = new
        {
            model = "gpt-5.2",
            messages = new[] { new { role = "user", content = message } },
            stream = true
        };

        var response = await _httpClient.SendAsync(
            new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = JsonContent.Create(request)
            },
            HttpCompletionOption.ResponseHeadersRead
        );

        response.EnsureSuccessStatusCode();

        var stream = await response.Content.ReadAsStreamAsync();

        await foreach (var sseItem in SseParser.Create(stream).EnumerateAsync())
        {
            if (sseItem.Data == "[DONE]") yield break;

            var chunk = JsonSerializer.Deserialize<OpenAiChunk>(sseItem.Data, JsonOptions);
            var content = chunk?.Choices?.FirstOrDefault()?.Delta?.Content;

            if (!string.IsNullOrEmpty(content))
            {
                yield return content;
            }
        }
    }
}

record ChatRequest(string Message);
record OpenAiChunk(List<Choice>? Choices );
record Choice(Delta? Delta, string? FinishReason );
record Delta(string? Content);
