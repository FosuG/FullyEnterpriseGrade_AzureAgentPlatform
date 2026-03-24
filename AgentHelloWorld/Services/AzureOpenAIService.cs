using Azure;
using Azure.AI.Inference;
using System;
using System.Threading.Tasks;

namespace AgentHelloWorld.Services
{
    public class AzureOpenAIService : IAzureOpenAIService
    {
        private readonly ChatCompletionsClient _client;
        private readonly string _deployment;

        public AzureOpenAIService()
        {
            string endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
                ?? throw new Exception("Missing AZURE_OPENAI_ENDPOINT");

            string key = Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY")
                ?? throw new Exception("Missing AZURE_OPENAI_KEY");

            _deployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT")
                ?? throw new Exception("Missing AZURE_OPENAI_DEPLOYMENT");

            _client = new ChatCompletionsClient(
                new Uri(endpoint),
                new AzureKeyCredential(key)
            );
        }

        public async Task<string> GenerateChatReplyAsync(string systemPrompt, string userMessage)
        {
            var options = new ChatCompletionsOptions()
            {
                MaxTokens = 300,
                Temperature = 0.7f,
                Model = _deployment // deployment goes HERE
            };

            options.Messages.Add(new ChatRequestSystemMessage(systemPrompt));
            options.Messages.Add(new ChatRequestUserMessage(userMessage));

            
var response = await _client.CompleteStreamingAsync(options);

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
                    // item is a byte (or sbyte)
                    output += (char)item;
                }
            }
        }
    }
}





return output;

        }
    }
}