using System.Net.Http.Headers;
using System.Text;
using AI_Chat.AI;
using AI_Chat.AI.OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddHttpClient("OpenAI", client =>
{
    client.BaseAddress = new Uri("https://api.openai.com/v1/");
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        "Bearer",
        Environment.GetEnvironmentVariable("OpenAiConfig__OPEN_AI_API_KEY")
    );
});

builder.Services
    .AddScoped<OpenAIChatClient>()
    .AddKeyedScoped<IAIChatClient>(nameof(OpenAIChatClient),
        (sp, _) => sp.GetRequiredService<OpenAIChatClient>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("api/ai/chat/openai",
    static ([FromKeyedServices(nameof(OpenAIChatClient))] IAIChatClient chatClient, ChatRequest request) =>
    {
        return Results.Stream(async stream =>
        {
            await foreach (var chunk in chatClient.ChatAsync(request.Message))
            {
                await stream.WriteAsync(Encoding.UTF8.GetBytes(chunk));
                await stream.FlushAsync();
            }
        }, "text/plain; charset=utf-8");
    }
);

app.Run();
