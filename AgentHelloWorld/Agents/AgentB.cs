using System;
using AgentHelloWorld.Services;

namespace AgentHelloWorld.Agents
{
    public class AgentB : IAgent
    {
        private readonly IMemoryService _memoryService;
        public string Name => "Agent B";

        public AgentB(IMemoryService memoryService)
        {
            _memoryService = memoryService;
        }

        public async Task<string> RespondAsync(string input)
        {
            await Task.Delay(200);
            if (string.IsNullOrEmpty(input))
            {
                await _memoryService.AddAsync("<start>");
                return "INITIATION COMPLETE. Agent B is online.";
            }

            await _memoryService.AddAsync(input);

            // Robotic, factual, emotionless response
            return $"INPUT RECEIVED: '{input}'. OPERATION SUCCESS.";
        }
        public async Task<IReadOnlyList<string>> GetMemoryAsync() => await _memoryService.GetAllAsync();
    }
}
