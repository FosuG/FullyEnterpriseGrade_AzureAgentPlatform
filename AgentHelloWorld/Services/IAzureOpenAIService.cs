using System.Threading.Tasks;

namespace AgentHelloWorld.Services
{
    public interface IAzureOpenAIService
    {
        // Chat completion (already have this)
        Task<string> GenerateChatReplyAsync(string systemPrompt, string userMessage);

        // Embeddings (needed for chunking, RAG, vector search)
        Task<float[]> GenerateEmbeddingAsync(string text);
    }
}

