using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AgentHelloWorld.Services
{
    public class MockAzureOpenAIService : IAzureOpenAIService
    {
        //
        // MOCK CHAT COMPLETION
        //
        public Task<string> GenerateChatReplyAsync(string systemPrompt, string userMessage)
        {
            // Simple routing: keyword-based response
            if (userMessage.Contains("friendly", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult("A");

            if (userMessage.Contains("robot", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult("B");

            return Task.FromResult("A"); // deterministic fallback
        }

        //
        // MOCK EMBEDDINGS
        // Deterministic SHA256 → 32-dimensional vector
        //
        public Task<float[]> GenerateEmbeddingAsync(string text)
        {
            using SHA256 sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text));

            float[] vector = new float[32];
            for (int i = 0; i < 32; i++)
                vector[i] = hash[i] / 255f;

            return Task.FromResult(vector);
        }
    }
}