using AgentHelloWorld.Agents;
using AgentHelloWorld.Services;
using Moq;
using Xunit;

namespace AgentHelloWorld.Tests.Unit
{
    public class OrchestratorAgent_Tests
    {
        [Fact]
        public async Task Routes_To_AgentA_When_InputContainsFriendly()
        {
            var mem = new InMemoryMemoryService();
            var llm = new Mock<IAzureOpenAIService>();

            var agentA = new Mock<IAgent>();
            var agentB = new Mock<IAgent>();

            agentA.Setup(a => a.RespondAsync("friendly message"))
                .ReturnsAsync("A handled");

            var orchestrator = new OrchestratorAgent(agentA.Object, agentB.Object, mem, llm.Object);

            var result = await orchestrator.RouteMessageAsync("friendly message");

            Assert.Equal("A handled", result);
        }

        [Fact]
        public async Task Routes_To_AgentB_When_InputContainsRobot()
        {
            var mem = new InMemoryMemoryService();
            var llm = new Mock<IAzureOpenAIService>();

            var agentA = new Mock<IAgent>();
            var agentB = new Mock<IAgent>();

            agentB.Setup(a => a.RespondAsync("robot stuff"))
                .ReturnsAsync("B handled");

            var orchestrator = new OrchestratorAgent(agentA.Object, agentB.Object, mem, llm.Object);

            var result = await orchestrator.RouteMessageAsync("robot stuff");

            Assert.Equal("B handled", result);
        }

        [Fact]
        public async Task Routes_Using_LLM_When_Ambiguous()
        {
            var mem = new InMemoryMemoryService();

            var llm = new Mock<IAzureOpenAIService>();
            llm.Setup(l => l.GenerateChatReplyAsync(
                It.IsAny<string>(),
                "unknown input"))
                .ReturnsAsync("A");

            var agentA = new Mock<IAgent>();
            agentA.Setup(a => a.RespondAsync("unknown input"))
                .ReturnsAsync("A handled");

            var agentB = new Mock<IAgent>();

            var orchestrator = new OrchestratorAgent(agentA.Object, agentB.Object, mem, llm.Object);

            var result = await orchestrator.RouteMessageAsync("unknown input");

            Assert.Equal("A handled", result);
        }
    }
}