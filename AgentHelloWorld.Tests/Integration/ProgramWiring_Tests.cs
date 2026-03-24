using AgentHelloWorld.Agents;
using AgentHelloWorld.Services;
using Xunit;

namespace AgentHelloWorld.Tests.Integration
{
    public class ProgramWiring_Tests
    {
        [Fact]
        public async Task Orchestrator_Is_Fully_Wired_And_Does_Not_Throw()
        {
            // ARRANGE
            var memA = new InMemoryMemoryService();
            var memB = new InMemoryMemoryService();
            var memO = new InMemoryMemoryService();

            // ❗ IMPORTANT:
            // We CANNOT use AzureOpenAIService here because it tries to read env vars.
            // Instead we stub IAzureOpenAIService manually to mimic Program.cs.
            var llm = new StubLlm();

            var agentA = new AgentA(memA, llm);
            var agentB = new AgentB(memB, llm);

            var orchestrator = new OrchestratorAgent(agentA, agentB, memO, llm);

            // ACT
            var result = await orchestrator.RouteMessageAsync("test message");

            // ASSERT
            Assert.False(string.IsNullOrWhiteSpace(result));
        }

        
    [Fact]
    public async Task Orchestrator_Should_Handle_Null_Input()
    {
        var memA = new InMemoryMemoryService();
        var memB = new InMemoryMemoryService();
        var memO = new InMemoryMemoryService();

        var llm = new StubLlm();
        var agentA = new AgentA(memA, llm);
        var agentB = new AgentB(memB, llm);

        var orchestrator = new OrchestratorAgent(agentA, agentB, memO, llm);

        var result = await orchestrator.RouteMessageAsync(null);

        Assert.NotNull(result);
    }


        private class StubLlm : IAzureOpenAIService
        {
            //public Task<string> GenerateChatReplyAsync(string sys, string msg)
            //    => Task.FromResult("stub reply");
            
            public Task<string> GenerateChatReplyAsync(string sys, string msg)
            {
                Assert.False(string.IsNullOrWhiteSpace(msg)); // enforce correct behavior
                return Task.FromResult("A");
            }

        }
    }
}