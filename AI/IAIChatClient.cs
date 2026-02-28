namespace AI_Chat.AI;

public interface IAIChatClient
{
    IAsyncEnumerable<string> ChatAsync(string message);
}
