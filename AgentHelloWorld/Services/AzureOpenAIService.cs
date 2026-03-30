using Azure;
using Azure.AI.Inference;
using System;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace AgentHelloWorld.Services
{
    public class AzureOpenAIService : IAzureOpenAIService
    {
        private readonly ChatCompletionsClient _chatClient;
        private readonly EmbeddingsClient _embeddingClient;

        private readonly string _chatDeployment;
        private readonly string _embeddingDeployment;

        public AzureOpenAIService()
        {
            string endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
                ?? throw new Exception("Missing AZURE_OPENAI_ENDPOINT");

            string key = Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY")
                ?? throw new Exception("Missing AZURE_OPENAI_KEY");

            _chatDeployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT")
                ?? throw new Exception("Missing AZURE_OPENAI_DEPLOYMENT");

            _embeddingDeployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_EMBEDDING_DEPLOYMENT")
                ?? "text-embedding-3-large";

            var uri = new Uri(endpoint);
            var credential = new AzureKeyCredential(key);

            _chatClient = new ChatCompletionsClient(uri, credential);
            _embeddingClient = new EmbeddingsClient(uri, credential);
        }

        // ============================================================
        //   STREAMING CHAT COMPLETIONS (Your original code)
        // ============================================================
        public async Task<string> GenerateChatReplyAsync(string systemPrompt, string userMessage)
        {
            var options = new ChatCompletionsOptions
            {
                MaxTokens = 300,
                Temperature = 0.7f,
                Model = _chatDeployment
            };

            options.Messages.Add(new ChatRequestSystemMessage(systemPrompt));
            options.Messages.Add(new ChatRequestUserMessage(userMessage));

            try
            {
                var response = await _chatClient.CompleteStreamingAsync(options);

                string output = "";

                await foreach (var update in response)
                {
                    if (update.Choices != null)
                    {
                        foreach (var choice in update.Choices)
                        {
                            var delta = choice.Delta;

                            if (delta?.Content != null)
                            {
                                foreach (var item in delta.Content)
                                {
                                    output += (char)item;
                                }
                            }
                        }
                    }
                }

                return output;
            }
            catch (Exception ex)
            {
                return $"[Azure Chat Error: {ex.Message}]";
            }
        }

        // ============================================================
        //       EMBEDDINGS (CORRECT VERSION FOR Inference SDK)
        // ============================================================
        public async Task<float[]> GenerateEmbeddingAsync(string text)
        {
            try
            {
                var request = new EmbeddingsOptions(new[] { text })
                {
                    Model = _embeddingDeployment
                };

                var result = await _embeddingClient.EmbedAsync(request);

                // Azure.AI.Inference returns BinaryData here:
                //   result.Value.Data[0].Embedding : BinaryData
                //
                // We deserialize it to float[]
                var embedding = result.Value.Data[0].Embedding.ToObjectFromJson<float[]>();

                return embedding;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Embedding failed: {ex.Message}");
                return FallbackEmbedding(text);
            }
        }

        // ============================================================
        //               FALLBACK (for Foundry downtime)
        // ============================================================
        private float[] FallbackEmbedding(string text)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text));

            float[] vec = new float[32];
            for (int i = 0; i < 32; i++)
                vec[i] = hash[i] / 255f;

            return vec;
        }
    }
}