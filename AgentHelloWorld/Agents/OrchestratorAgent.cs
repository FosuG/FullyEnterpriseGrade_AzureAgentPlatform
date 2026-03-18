using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgentHelloWorld.Services;

namespace AgentHelloWorld.Agents
{
    public class OrchestratorAgent : IOrchestrator
    {
        private readonly IMemoryService _globalMemoryService;
        private readonly AgentA _agentA;
        private readonly AgentB _agentB;

        public string Name => "Orchestrator";

        public OrchestratorAgent(AgentA agentA, AgentB agentB, IMemoryService memoryService)
        {
            _globalMemoryService = memoryService;
            _agentA = agentA;
            _agentB = agentB;
        }

        public async Task<string> RouteMessageAsync(string input)
        {
            // Save to global memory
            await _globalMemoryService.AddAsync(input ?? "<start>");

            // Simple rule:
            // If message contains "happy" → send to friendly Agent A
            // Otherwise → send to robotic Agent B
            if (input != null && input.Contains("happy", StringComparison.OrdinalIgnoreCase))
            {
                var responseA = await _agentA.RespondAsync(input);
                await _globalMemoryService.AddAsync($"A: {responseA}");
                return responseA;
            }
            else
            {
                var responseB = await _agentB.RespondAsync(input);
                await _globalMemoryService.AddAsync($"B: {responseB}");
                return responseB;
            }
        }

        public async Task<IReadOnlyList<string>> GetGlobalMemoryAsync() => await _globalMemoryService.GetAllAsync();
    }
}