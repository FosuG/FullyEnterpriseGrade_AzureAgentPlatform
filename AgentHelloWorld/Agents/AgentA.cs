using System;
using AgentHelloWorld.Services;

namespace AgentHelloWorld.Agents
{
    
    public class AgentA : IAgent
    {
        private readonly IMemoryService _memoryService;
        public string Name => "Agent A";

        public AgentA(IMemoryService memoryService)
        {
            _memoryService = memoryService;
        }

        public async Task<string> RespondAsync(string input)
        {
            await Task.Delay(200); // Simulate work
            if (string.IsNullOrEmpty(input))
            {
                await _memoryService.AddAsync("<start>");
                return "Hi there! 😊 I’m Agent A — so happy to get started!";
            }

            await _memoryService.AddAsync(input);

            // Friendly reply using memory context
            return $"Thanks for sharing that! I really appreciate it. You said: '{input}'";
        }
        public async Task<IReadOnlyList<string>> GetMemoryAsync() => await _memoryService.GetAllAsync();
    }
}
