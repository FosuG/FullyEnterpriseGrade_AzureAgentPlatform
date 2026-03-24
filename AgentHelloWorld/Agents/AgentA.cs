using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using AgentHelloWorld.Services;

namespace AgentHelloWorld.Agents
{
    public class AgentA : IAgent
    {
        private readonly IMemoryService _memoryService;
        private readonly IAzureOpenAIService _llm;

        public string Name => "Agent A";

        public AgentA(IMemoryService memoryService, IAzureOpenAIService llm)
        {
            _memoryService = memoryService;
            _llm = llm;
        }

        public async Task<string> RespondAsync(string input)
        {
            await Task.Delay(200); // keep your original "simulate work"

            if (string.IsNullOrEmpty(input))
            {
                await _memoryService.AddAsync("<start>");
                return "Hi there! 😊 I’m Agent A — so happy to get started!";
            }

            // Store the new memory
            await _memoryService.AddAsync(input);

            // Friendly tone via LLM
            string systemPrompt =
                "You are a joyful, friendly, upbeat assistant. " +
                "Always respond with warmth, positivity, and supportive language.";

            string reply = await _llm.GenerateChatReplyAsync(systemPrompt, input);

            return reply;
        }

        public async Task<IReadOnlyList<string>> GetMemoryAsync() =>
            await _memoryService.GetAllAsync();
    }
}

