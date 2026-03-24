using System.Threading.Tasks;

namespace AgentHelloWorld.Services
{
    public interface IAzureOpenAIService
    {
        Task<string> GenerateChatReplyAsync(string systemPrompt, string userMessage);
    }
}

