using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using AgentHelloWorld.Services;

namespace AgentHelloWorld.Agents
{
    public class AgentB : IAgent
    {
        private readonly IMemoryService _memoryService;
        private readonly IAzureOpenAIService _llm;

        public string Name => "Agent B";

        public AgentB(IMemoryService memoryService, IAzureOpenAIService llm)
        {
            _memoryService = memoryService;
            _llm = llm;
        }

        public async Task<string> RespondAsync(string input)
        {
            // Simulate delay from old code
            await Task.Delay(200);

            if (string.IsNullOrEmpty(input))
            {
                await _memoryService.AddAsync("<start>");
                return "INITIATION COMPLETE. Agent B is online.";
            }

            await _memoryService.AddAsync(input);

            // Use a robotic, concise LLM-driven personality
            string systemPrompt =
                "You are a robotic, emotionless, highly factual assistant. " +
                "Respond in a concise, structured format. " +
                "Avoid unnecessary words. Output minimal technical confirmations.";

            string reply = await _llm.GenerateChatReplyAsync(systemPrompt, input);

            return reply;
        }

        public async Task<IReadOnlyList<string>> GetMemoryAsync() =>
            await _memoryService.GetAllAsync();
    }
}
