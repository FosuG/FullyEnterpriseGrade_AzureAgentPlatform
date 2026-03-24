using System.Threading.Tasks;
using AgentHelloWorld.Services;

namespace AgentHelloWorld.Agents
{
    public class OrchestratorAgent : IOrchestrator
    {
        private readonly IAgent _agentA;
        private readonly IAgent _agentB;
        private readonly IMemoryService _memory;
        private readonly IAzureOpenAIService _llm;

        public string Name => "Orchestrator";

        public OrchestratorAgent(
            IAgent agentA,
            IAgent agentB,
            IMemoryService memory,
            IAzureOpenAIService llm)
        {
            _agentA = agentA;
            _agentB = agentB;
            _memory = memory;
            _llm = llm;
        }

        public async Task<string> RouteMessageAsync(string? input)
        {
            // Safe memory storage
            var safeInput = input ?? "<null>";
            await _memory.AddAsync(safeInput);

            // Hardcoded routing if applicable
            if (!string.IsNullOrWhiteSpace(input) && input.Contains("friendly", StringComparison.OrdinalIgnoreCase))
                return await _agentA.RespondAsync(safeInput);

            if (!string.IsNullOrWhiteSpace(input) && input.Contains("robot", StringComparison.OrdinalIgnoreCase))
                return await _agentB.RespondAsync(safeInput);

            // Fallback to LLM routing using safe content
            string sys = "You are a routing engine. Answer with ONLY 'A' or 'B'.";
            string decision = await _llm.GenerateChatReplyAsync(sys, safeInput);

            if (decision.Trim().StartsWith("A", StringComparison.OrdinalIgnoreCase))
                return await _agentA.RespondAsync(safeInput);

            return await _agentB.RespondAsync(safeInput);
        }

    }
}
